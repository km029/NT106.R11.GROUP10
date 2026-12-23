$path = 'D:\nt106\NT106.R11.GROUP10\NT106_GROUP10\ReelsControl.cs'
$t = [System.IO.File]::ReadAllText($path)
$old = @"
            // Nh�ng control tr�nh ph�t video (Dock = Fill) v�o pnlVideoHost v� dua xu?ng du?i l?p overlay
            _player = new EmbeddedVideoPlayer
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            pnlVideoHost.Controls.Add(_player);
            _player.SendToBack();

            this.Disposed += (s, e) =>
            {
                try { _player?.StopMedia(); } catch { }
            };
"@
$new = @"
            // Nhúng control trình phát video (Dock = Fill) vào pnlVideoHost và đưa xuống dưới lớp overlay
            _player = new EmbeddedVideoPlayer
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            pnlVideoHost.Controls.Add(_player);
            _player.SendToBack();

            // Đưa overlay lên trên video (z-order)
            picAvatar.BringToFront();
            btnLike.BringToFront();
            lblLikeCount.BringToFront();
            btnPrev.BringToFront();
            btnNext.BringToFront();
            lblAuthorName.BringToFront();
            lblTime.BringToFront();
            lblCaption.BringToFront();
            lblEmpty.BringToFront();

            // Bấm vào vùng video để tạm dừng / phát tiếp
            pnlVideoHost.Click += (s, e) => TogglePlayPause();

            this.Disposed += (s, e) =>
            {
                try { _player?.StopMedia(); } catch { }
            };
"@
if (-not $t.Contains($old)) { Write-Output "NOT FOUND"; exit 1 }
[System.IO.File]::WriteAllText($path, $t.Replace($old, $new), [System.Text.Encoding]::UTF8)
Write-Output "ok"
