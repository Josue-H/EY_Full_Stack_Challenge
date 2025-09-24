import { useEffect, useState } from "react";
import { getItems } from "../services/itemsService";
import ItemCard from "./ItemCard";
import { Link } from "react-router-dom";

function ItemsList() {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    getItems()
      .then(data => {
        setItems(data);
        setLoading(false);
      })
      .catch(err => {
        setError(err.message);
        setLoading(false);
      });
  }, []);

  if (loading) {
    return <div className="text-center my-5">Cargando...</div>;
  }

  if (error) {
    return <div className="alert alert-danger">{error}</div>;
  }

  return (
    <div className="container my-4">
      <div className="d-flex justify-content-between align-items-center mb-3">
        <h1 className="h3">Lista de Productos</h1>
        <Link to="/crear" className="btn btn-success">
          <i className="bi bi-plus-circle"></i> Crear Producto
        </Link>
        <Link to="/classify" className="btn btn-outline-primary">
          <i className="bi bi-image"></i> Clasificar Imagen
        </Link>
      </div>

      {items.length === 0 ? (
        <div className="alert alert-info">No hay productos disponibles.</div>
      ) : (
        <div className="row">
          {items.map(item => (
            <div key={item.id} className="col-md-4 col-lg-3 mb-4">
              <ItemCard item={item} />
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export default ItemsList;
