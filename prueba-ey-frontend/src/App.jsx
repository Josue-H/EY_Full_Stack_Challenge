
import ItemsList from "./components/ItemsList";
import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import ItemDetail from "./components/ItemDetail";
import ItemForm from "./components/ItemForm";
import ImageClassifier from "./components/ImageClassifier";

function App() {
  return (
    <Router>
      <div style={{ padding: "20px", fontFamily: "Arial, sans-serif" }}>
        <Routes>
          <Route path="/" element={<ItemsList />} />
          <Route path="/items/:id" element={<ItemDetail />} />
          <Route path="/crear" element={<ItemForm />} />
          <Route path="/editar/:id" element={<ItemForm />} />
          <Route path="/classify" element={<ImageClassifier />} />
        </Routes>
      </div>
    </Router>
  );
}

export default App;
