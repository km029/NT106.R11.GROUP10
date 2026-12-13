-- ============================================================================
-- SUPABASE BACKEND CHO MODULE REELS (PHẦN 2.1)
-- Chạy toàn bộ đoạn này trong Supabase Dashboard -> SQL Editor -> Run
-- ============================================================================

-- gen_random_uuid() có sẵn trên Supabase (pgcrypto). Nếu báo lỗi, mở comment dòng này:
-- CREATE EXTENSION IF NOT EXISTS pgcrypto WITH SCHEMA extensions;


-- ----------------------------------------------------------------------------
-- 1. BẢNG public.reels - lưu video ngắn
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS public.reels (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    video_url text NOT NULL,
    caption text NOT NULL DEFAULT '',
    privacy text NOT NULL DEFAULT 'public',
    created_at timestamptz NOT NULL DEFAULT now()
);

-- Tăng tốc lấy danh sách mới nhất / lấy theo tác giả
CREATE INDEX IF NOT EXISTS idx_reels_created_at ON public.reels (created_at DESC);
CREATE INDEX IF NOT EXISTS idx_reels_user_id ON public.reels (user_id);


-- ----------------------------------------------------------------------------
-- 2. BẢNG public.reel_likes - lưu lượt thả tim
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS public.reel_likes (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    reel_id uuid NOT NULL REFERENCES public.reels(id) ON DELETE CASCADE,
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    created_at timestamptz NOT NULL DEFAULT now(),

    -- Một người chỉ được thả tim một video 1 lần
    CONSTRAINT reel_likes_unique_reel_user UNIQUE (reel_id, user_id)
);

-- Tăng tốc đếm số tim và kiểm tra "đã tim chưa"
CREATE INDEX IF NOT EXISTS idx_reel_likes_reel_id ON public.reel_likes (reel_id);
CREATE INDEX IF NOT EXISTS idx_reel_likes_user_id ON public.reel_likes (user_id);


-- ----------------------------------------------------------------------------
-- 3. ROW LEVEL SECURITY (RLS)
-- ----------------------------------------------------------------------------
ALTER TABLE public.reels ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.reel_likes ENABLE ROW LEVEL SECURITY;

-- Xem video: video công khai hoặc video của chính mình
DROP POLICY IF EXISTS "Users can view public reels" ON public.reels;
CREATE POLICY "Users can view public reels"
ON public.reels FOR SELECT
TO authenticated
USING (privacy = 'public' OR user_id = auth.uid());

-- Ai cũng có thể xem dòng like để đếm số tim / biết mình đã tim chưa
DROP POLICY IF EXISTS "Users can view reel likes" ON public.reel_likes;
CREATE POLICY "Users can view reel likes"
ON public.reel_likes FOR SELECT
TO authenticated
USING (true);

-- Chỉ thêm lượt tim bằng chính tài khoản đang đăng nhập
DROP POLICY IF EXISTS "Users can like reels" ON public.reel_likes;
CREATE POLICY "Users can like reels"
ON public.reel_likes FOR INSERT
TO authenticated
WITH CHECK (auth.uid() = user_id);

-- Chỉ bỏ lượt tim của chính mình
DROP POLICY IF EXISTS "Users can unlike their own reels" ON public.reel_likes;
CREATE POLICY "Users can unlike their own reels"
ON public.reel_likes FOR DELETE
TO authenticated
USING (auth.uid() = user_id);

-- Chỉ được đăng / sửa / xóa video của chính mình
DROP POLICY IF EXISTS "Users can insert their own reels" ON public.reels;
CREATE POLICY "Users can insert their own reels"
ON public.reels FOR INSERT
TO authenticated
WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Users can update their own reels" ON public.reels;
CREATE POLICY "Users can update their own reels"
ON public.reels FOR UPDATE
TO authenticated
USING (auth.uid() = user_id)
WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Users can delete their own reels" ON public.reels;
CREATE POLICY "Users can delete their own reels"
ON public.reels FOR DELETE
TO authenticated
USING (auth.uid() = user_id);

-- Quyền thuộc tính bảng (RLS vẫn áp dụng)
GRANT USAGE ON SCHEMA public TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.reels TO authenticated;
GRANT SELECT, INSERT, DELETE ON public.reel_likes TO authenticated;


-- ----------------------------------------------------------------------------
-- 4. HÀM RPC toggle_reel_like(p_reel_id uuid)
--    - Đã tim  -> bỏ tim
--    - Chưa tim -> thả tim
--    Trả về 1 dòng: (is_liked boolean, like_count bigint)
--    Khớp với SupabaseReelsService.ToggleLikeAsync trong C#.
-- ----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.toggle_reel_like(p_reel_id uuid)
RETURNS TABLE (is_liked boolean, like_count bigint)
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id uuid := auth.uid();
    v_exists  boolean;
BEGIN
    IF v_user_id IS NULL THEN
        RAISE EXCEPTION 'Ban can dang nhap de tha tim video.';
    END IF;

    SELECT EXISTS (
        SELECT 1
        FROM public.reel_likes
        WHERE reel_id = p_reel_id AND user_id = v_user_id
    ) INTO v_exists;

    IF v_exists THEN
        DELETE FROM public.reel_likes
        WHERE reel_id = p_reel_id AND user_id = v_user_id;
    ELSE
        INSERT INTO public.reel_likes (reel_id, user_id)
        VALUES (p_reel_id, v_user_id)
        ON CONFLICT (reel_id, user_id) DO NOTHING;
    END IF;

    -- Trả về đúng 1 dòng: cột 1 = is_liked, cột 2 = like_count
    RETURN QUERY
    SELECT
        EXISTS (
            SELECT 1 FROM public.reel_likes rl
            WHERE rl.reel_id = p_reel_id AND rl.user_id = v_user_id
        ),
        (
            SELECT COUNT(*) FROM public.reel_likes rl
            WHERE rl.reel_id = p_reel_id
        );
END;
$$;

REVOKE ALL ON FUNCTION public.toggle_reel_like(uuid) FROM PUBLIC;
GRANT EXECUTE ON FUNCTION public.toggle_reel_like(uuid) TO authenticated;

-- Nạp lại schema cache để PostgREST thấy hàm/bảng mới
NOTIFY pgrst, 'reload schema';


-- ----------------------------------------------------------------------------
-- 5. (TÙY CHỌN) Bucket Storage chứa video - chỉ cần nếu chưa có bucket "reels"
-- ----------------------------------------------------------------------------
-- INSERT INTO storage.buckets (id, name, public)
-- VALUES ('reels', 'reels', true)
-- ON CONFLICT (id) DO NOTHING;
--
-- DROP POLICY IF EXISTS "Anyone can view reel videos" ON storage.objects;
-- CREATE POLICY "Anyone can view reel videos"
-- ON storage.objects FOR SELECT
-- USING (bucket_id = 'reels');
--
-- DROP POLICY IF EXISTS "Users can upload their own reel videos" ON storage.objects;
-- CREATE POLICY "Users can upload their own reel videos"
-- ON storage.objects FOR INSERT TO authenticated
-- WITH CHECK (bucket_id = 'reels' AND (storage.foldername(name))[1] = auth.uid()::text);
--
-- DROP POLICY IF EXISTS "Users can delete their own reel videos" ON storage.objects;
-- CREATE POLICY "Users can delete their own reel videos"
-- ON storage.objects FOR DELETE TO authenticated
-- USING (bucket_id = 'reels' AND (storage.foldername(name))[1] = auth.uid()::text);
