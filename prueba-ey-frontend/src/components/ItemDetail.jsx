import { useEffect, useState } from "react";
import { useNavigate, useParams, Link } from "react-router-dom";
import { getItemById, deleteItem } from "../services/itemsService";
import API_URL from "../api";

function ItemDetail() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [item, setItem] = useState(null);
    const [error, setError] = useState(null);

    useEffect(() => {
        getItemById(id)
            .then(setItem)
            .catch(err => setError(err.message));
    }, [id]);

    const handleDelete = async () => {
        if (window.confirm("¿Seguro que quieres eliminar este producto?")) {
            await deleteItem(id);
            navigate("/");
        }
    };

    if (error) {
        return <div className="alert alert-danger">{error}</div>;
    }
    if (!item) {
        return <div className="text-center my-5">Cargando...</div>;
    }

    return (
        <div className="container my-4">
            <div className="card shadow">
                {item.imagenUrl && (
                    <div className="text-center my-3">
                        <img
                            src={`${API_URL}${item.imagenUrl}`}
                            alt={item.nombre}
                            className="img-fluid rounded"
                            style={{
                                maxWidth: "300px",   
                                height: "auto",
                                objectFit: "contain" 
                            }}
                        />
                    </div>
                )}
                <div className="card-body">
                    <h2 className="card-title">{item.nombre}</h2>
                    <p className="card-text text-muted">
                        {item.descripcion || "Sin descripción"}
                    </p>
                    <p className="h5 text-success fw-bold">Q{item.precio}</p>
                    <p className="text-secondary small">
                        Creado: {new Date(item.fechaCreacion).toLocaleString()}
                    </p>

                    <div className="d-flex gap-2 mt-3">
                        <button
                            onClick={handleDelete}
                            className="btn btn-danger flex-fill"
                        >
                            <i className="bi bi-trash"></i> Eliminar
                        </button>

                        <Link to={`/editar/${item.id}`} className="flex-fill">
                            <button className="btn btn-primary w-100">
                                <i className="bi bi-pencil-square"></i> Editar
                            </button>
                        </Link>
                    </div>
                </div>
            </div>
        </div>
    );
}

export default ItemDetail;
