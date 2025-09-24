import API_URL from "../api";

export async function getItems() {
  const response = await fetch(`${API_URL}/items`);
  if (!response.ok) {
    throw new Error("Error al obtener los items");
  }
  return response.json();
}

export async function getItemById(id) {
  const res = await fetch(`${API_URL}/items/${id}`);
  if (!res.ok) throw new Error("Error al obtener el item");
  return res.json();
}

export async function createItem(item, file) {
  const formData = new FormData();
  formData.append("nombre", item.nombre);
  formData.append("descripcion", item.descripcion);
  formData.append("precio", item.precio);

  if (file) {
    formData.append("file", file);
  }

  const res = await fetch(`${API_URL}/items`, {
    method: "POST",
    body: formData,
  });

  if (!res.ok) throw new Error("Error al crear el item");
  return res.json();
}

export async function updateItem(id, item, file) {
  const formData = new FormData();
  formData.append("nombre", item.nombre);
  formData.append("descripcion", item.descripcion);
  formData.append("precio", item.precio);

  if (file) {
    formData.append("file", file);
  }

  const res = await fetch(`${API_URL}/items/${id}`, {
    method: "PUT",
    body: formData,
  });

  if (!res.ok) throw new Error("Error al actualizar el item");
  return res.json();
}

export async function deleteItem(id) {
  const res = await fetch(`${API_URL}/items/${id}`, { method: "DELETE" });
  if (!res.ok) throw new Error("Error al eliminar el item");
  return true;
}
