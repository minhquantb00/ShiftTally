const STORAGE_KEY = "shifttally.lastLinePath";

/** Nhớ địa chỉ đăng nhập của line, để bấm "Đổi người" không phải quét lại QR. */
export function rememberLinePath(path) {
  try {
    localStorage.setItem(STORAGE_KEY, path);
  } catch {
    // Trình duyệt chặn lưu trữ thì người dùng quét lại QR.
  }
}

export function getLastLinePath() {
  try {
    const path = localStorage.getItem(STORAGE_KEY);
    return path?.startsWith("/l/") ? path : null;
  } catch {
    return null;
  }
}
