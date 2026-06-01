# Visor y Editor de Documentos
Aplicación Windows Forms (.NET 8) para visualizar PDFs y editar documentos Word.

---

## Requisitos previos

| Herramienta | Versión mínima |
|-------------|---------------|
| Visual Studio | 2022 (cualquier edición) |
| .NET SDK | 8.0 Windows |
| Sistema operativo | Windows 10/11 |

---

## Instalación paso a paso

### 1 — Clonar / descomprimir el proyecto

Descomprime el archivo ZIP en una carpeta de tu elección, por ejemplo:
```
C:\Proyectos\VisorEditorDocumentos\
```

### 2 — Abrir en Visual Studio

1. Abre **Visual Studio 2022**.
2. Selecciona **Abrir un proyecto o solución**.
3. Navega a la carpeta y abre `VisorEditorDocumentos.csproj`.

### 3 — Restaurar paquetes NuGet

Visual Studio restaurará automáticamente los paquetes al abrir el proyecto.  
Si no lo hace, ve al menú **Herramientas → Administrador de paquetes NuGet → Consola del administrador** y ejecuta:

```powershell
dotnet restore
```

O bien desde la **Consola del Administrador de Paquetes**:
```
Update-Package -reinstall
```

### 4 — Paquetes NuGet utilizados

| Paquete | Versión | Propósito |
|---------|---------|-----------|
| `DocumentFormat.OpenXml` | 3.0.1 | Lectura y escritura de archivos .docx |
| `PdfiumViewer` | 2.13.0.0 | Renderizado de páginas PDF |
| `PdfiumViewer.Native.x86_64.v8-xfa` | 2018.4.8.256 | DLL nativa de Pdfium (64-bit) |

> **Nota:** El paquete nativo `PdfiumViewer.Native.x86_64.v8-xfa` incluye `pdfium.dll`
> y la copia automáticamente al directorio de salida.  
> Si necesitas soporte x86, añade también `PdfiumViewer.Native.x86.v8-xfa`.

### 5 — Compilar y ejecutar

1. Selecciona la configuración **Debug** o **Release**.
2. Pulsa **F5** o haz clic en **▶ Iniciar**.

---

## Estructura del proyecto

```
VisorEditorDocumentos/
│
├── Program.cs                   → Punto de entrada
├── VisorEditorDocumentos.csproj → Archivo de proyecto (.NET 8 Windows Forms)
│
├── Forms/
│   ├── MainForm.cs              → Lógica del formulario principal
│   └── MainForm.Designer.cs    → Layout visual generado
│
├── Services/
│   ├── PdfService.cs            → Lógica de carga y renderizado de PDF
│   └── WordService.cs           → Lógica de lectura y escritura de DOCX
│
└── Controls/
    └── PdfViewerControl.cs      → Control personalizado de visualización PDF
```

---

## Funcionalidades

### PDF
- Visualización de páginas dentro de la aplicación (sin abrir Adobe Reader).
- Navegación entre páginas: primera, anterior, siguiente, última.
- Zoom: desde 25 % hasta 500 % en pasos de 25 %.
- Indicador de página actual y total.
- Solo lectura — no permite edición.

### Word (.docx)
- Carga y visualización del contenido del documento.
- Editor de texto con soporte para encabezados básicos.
- Guardar cambios en el mismo archivo.
- Guardar como nuevo archivo DOCX.
- Aviso al cerrar si hay cambios sin guardar.

### Interfaz general
- Tema oscuro moderno.
- Soporte para arrastrar y soltar archivos (Drag & Drop).
- Barra de estado informativa.
- Redimensionable.
- Manejo de errores con mensajes al usuario.

---

## Solución de problemas

### Error: "Unable to load DLL 'pdfium.dll'"
Asegúrate de haber instalado el paquete NuGet `PdfiumViewer.Native.x86_64.v8-xfa`.  
Comprueba que la arquitectura del proyecto coincida (x64 recomendado):
- Proyecto → Propiedades → Compilación → Destino de plataforma: **x64**

### El documento Word no conserva el formato exacto
El editor trabaja con texto plano enriquecido. El formato avanzado (colores,
imágenes, tablas complejas) puede perderse al guardar. Se recomienda usar
la opción **Guardar Como** para crear una copia antes de editar.

---

## Licencia
Proyecto de uso educativo. Librerías usadas bajo sus respectivas licencias:
- DocumentFormat.OpenXml — MIT License  
- PdfiumViewer — Apache 2.0  
- Pdfium — BSD 3-Clause
