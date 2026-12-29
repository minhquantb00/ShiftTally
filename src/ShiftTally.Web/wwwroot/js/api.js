const NETWORK_ERROR = { code: "NETWORK_ERROR", title: "Không kết nối được máy chủ. Kiểm tra mạng rồi thử lại." };
const UNEXPECTED_ERROR = { code: "UNEXPECTED_ERROR", title: "Có lỗi bất ngờ. Thử lại sau ít phút." };

/**
 * Gọi API. Luôn trả về { data } hoặc { error: { code, title } }, không ném lỗi,
 * nên nơi gọi chỉ phải xét hai trường hợp.
 */
export async function callApi(method, path, body) {
  let response;

  try {
    response = await fetch(path, {
      method,
      headers: body === undefined ? {} : { "Content-Type": "application/json" },
      body: body === undefined ? undefined : JSON.stringify(body)
    });
  } catch {
    return { error: NETWORK_ERROR };
  }

  const content = await readJson(response);

  if (response.ok) {
    return { data: content };
  }

  return { error: content?.code ? { code: content.code, title: content.title } : UNEXPECTED_ERROR };
}

async function readJson(response) {
  try {
    return await response.json();
  } catch {
    // Câu trả lời 204 hoặc trang lỗi của máy chủ trung gian không có JSON.
    return null;
  }
}
