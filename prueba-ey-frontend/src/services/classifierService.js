import API_URL from "../api";

export async function classifyImage(file) {
  const formData = new FormData();
  formData.append("file", file);

  const res = await fetch(`${API_URL}/images/classify`, {
    method: "POST",
    body: formData,
  });

  if (!res.ok) {
    throw new Error("Error al clasificar la imagen");
  }

  return res.json();
}
