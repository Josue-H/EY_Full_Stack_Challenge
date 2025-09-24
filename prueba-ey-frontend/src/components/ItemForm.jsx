import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { createItem, updateItem, getItemById } from "../services/itemsService";
import API_URL from "../api";

function ItemForm() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEdit = Boolean(id);

  const [form, setForm] = useState({
    nombre: "",
    descripcion: "",
    precio: 0,
  });
  const [file, setFile] = useState(null);
  const [preview, setPreview] = useState(null);

  useEffect(() => {
    if (isEdit) {
      getItemById(id).then(data => {
        setForm({
          nombre: data.nombre,
          descripcion: data.descripcion,
          precio: data.precio,
        });
        if (data.imagenUrl) {
          setPreview(`${API_URL}${data.imagenUrl}`);
        }
      });
    }
  }, [isEdit, id]);

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleFileChange = (e) => {
    const selected = e.target.files[0];
    setFile(selected);
    if (selected) {
      setPreview(URL.createObjectURL(selected));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (isEdit) {
      await updateItem(id, { ...form, precio: parseFloat(form.precio) }, file);
    } else {
      await createItem({ ...form, precio: parseFloat(form.precio) }, file);
    }

    navigate("/");
  };

  return (
    <div className="container my-4">
      <div className="card shadow">
        <div className="card-body">
          <h2 className="card-title mb-4">
            {isEdit ? "Editar Producto" : "Crear Producto"}
          </h2>

          <form onSubmit={handleSubmit}>

            <div className="mb-3">
              <label className="form-label">Nombre</label>
              <input
                type="text"
                name="nombre"
                value={form.nombre}
                onChange={handleChange}
                className="form-control"
                required
              />
            </div>


            <div className="mb-3">
              <label className="form-label">Descripción</label>
              <textarea
                name="descripcion"
                value={form.descripcion}
                onChange={handleChange}
                className="form-control"
                rows="3"
              ></textarea>
            </div>


            <div className="mb-3">
              <label className="form-label">Precio (Q)</label>
              <input
                type="number"
                name="precio"
                value={form.precio}
                onChange={handleChange}
                className="form-control"
                required
              />
            </div>

            <div className="mb-3">
              <label className="form-label">Imagen</label>
              <input
                type="file"
                accept="image/*"
                onChange={handleFileChange}
                className="form-control"
              />
              {preview && (
                <div className="mt-3 text-center">
                  <img
                    src={preview}
                    alt="preview"
                    className="img-thumbnail"
                    style={{ maxWidth: "200px" }}
                  />
                </div>
              )}
            </div>

            <button type="submit" className={`btn ${isEdit ? "btn-primary" : "btn-success"}`}>
              {isEdit ? (
                <>
                  <i className="bi bi-pencil-square"></i> Actualizar
                </>
              ) : (
                <>
                  <i className="bi bi-plus-circle"></i> Crear
                </>
              )}
            </button>
          </form>
        </div>
      </div>
    </div>
  );
}

export default ItemForm;
