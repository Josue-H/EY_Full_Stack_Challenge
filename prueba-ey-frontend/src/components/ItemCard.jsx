// src/components/ItemCard.jsx
import { useNavigate } from "react-router-dom";
import API_URL from "../api";

function ItemCard({ item }) {
  const navigate = useNavigate();
  const imageUrl = item.imagenUrl
    ? `${API_URL}${item.imagenUrl}`
    : "https://via.placeholder.com/300x200?text=Sin+Imagen";

  return (
    <div
      className="card h-100 shadow-sm"
      style={{ cursor: "pointer" }}
      onClick={() => navigate(`/items/${item.id}`)}
    >
      <img
        src={imageUrl}
        alt={item.nombre}
        className="card-img-top"
        style={{ height: "180px", objectFit: "cover" }}
      />
      <div className="card-body d-flex flex-column">
        <h5 className="card-title">{item.nombre}</h5>
        <p className="card-text text-muted flex-grow-1">
          {item.descripcion || "Sin descripción"}
        </p>
        <p className="fw-bold text-success">Q{item.precio}</p>
      </div>
    </div>
  );
}

export default ItemCard;
