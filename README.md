Prueba Técnica - Gestión de Productos

Este proyecto implementa una aplicación fullstack compuesta por:

Backend: API REST en .NET 8 con operaciones CRUD sobre Items (productos).

Frontend: Aplicación en React que consume la API.

Extras: Subida de imágenes y un endpoint para clasificación de imágenes con un modelo ONNX gratuito.

Requisitos previos

.NET 8 SDK

Node.js (v18 o superior) y npm

Visual Studio 2022 / VS Code 

Ejecución del proyecto

La aplicación requiere dos terminales abiertas: una para el backend y otra para el frontend.

1. Backend (.NET API)

Abrir Terminal 1 en la carpeta del backend:

cd EY.Items.Api
dotnet restore    Restaura dependencias NuGet
dotnet run        Levanta la API en localhost (puerto configurado en launchSettings.json)


Por defecto la API expone Swagger en:
http://localhost:7119/swagger

2. Frontend (React)

Abrir Terminal 2 en la carpeta del frontend:

cd prueba-ey-frontend        (o la carpeta donde está tu frontend React)
npm install      Instala dependencias
npm run dev        Inicia la app en http://localhost:5173/


Endpoints principales

GET /items → Lista todos los productos

GET /items/{id} → Obtiene un producto por ID

POST /items → Crea un producto (con imagen opcional)

PUT /items/{id} → Actualiza un producto (con imagen opcional)

DELETE /items/{id} → Elimina un producto

POST /images/classify → Clasifica una imagen con el modelo IA

Modelo de IA

Archivo ONNX: EY.Items.Api/Models/resnet50-v2-7.onnx

Labels: EY.Items.Api/Models/imagenet_labels.txt

Estos archivos se copian al publicar la API y permiten clasificar imágenes cargadas por el usuario.

Notas

Los paquetes NuGet están definidos en los .csproj. Basta ejecutar dotnet restore.

Las librerías del frontend están en package.json. Basta ejecutar npm install.

Se usó Dependency Injection para registrar servicios y repositorios.

Swagger está habilitado para explorar la API.