using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;

namespace VisorEditorDocumentos.Services
{
    /// <summary>
    /// Servicio encargado de leer, extraer y guardar documentos Word (.docx).
    /// Utiliza DocumentFormat.OpenXml (Open XML SDK).
    /// </summary>
    public class WordService
    {
        // -----------------------------------------------------------------------
        // Propiedades públicas
        // -----------------------------------------------------------------------

        /// <summary>Ruta del archivo Word actualmente cargado.</summary>
        public string? CurrentFilePath { get; private set; }

        /// <summary>Indica si hay un documento Word cargado.</summary>
        public bool IsLoaded => !string.IsNullOrEmpty(CurrentFilePath);

        // -----------------------------------------------------------------------
        // Carga del documento
        // -----------------------------------------------------------------------

        /// <summary>
        /// Carga un archivo .docx y extrae su contenido en texto plano.
        /// Devuelve el texto del documento para mostrarlo en el editor.
        /// </summary>
        /// <param name="filePath">Ruta completa del archivo .docx.</param>
        /// <returns>Texto extraído del documento.</returns>
        public string LoadDocument(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("El archivo no existe.", filePath);

            if (Path.GetExtension(filePath).ToLower() != ".docx")
                throw new InvalidOperationException("El archivo no es un documento Word (.docx).");

            CurrentFilePath = filePath;

            return ExtractText(filePath);
        }

        // -----------------------------------------------------------------------
        // Extracción de texto
        // -----------------------------------------------------------------------

        /// <summary>
        /// Extrae el texto de un documento .docx respetando saltos de línea
        /// y párrafos, usando Open XML SDK.
        /// </summary>
        private string ExtractText(string filePath)
        {
            var sb = new StringBuilder();

            using var wordDoc = WordprocessingDocument.Open(filePath, false);
            var body = wordDoc.MainDocumentPart?.Document?.Body;

            if (body == null)
                return string.Empty;

            foreach (var element in body.Elements())
            {
                if (element is Paragraph para)
                {
                    // Procesar cada párrafo
                    sb.AppendLine(GetParagraphText(para));
                }
                else if (element is Table table)
                {
                    // Procesar tablas
                    sb.AppendLine(GetTableText(table));
                }
            }

            return sb.ToString();
        }

        /// <summary>Obtiene el texto de un párrafo incluyendo formato básico.</summary>
        private string GetParagraphText(Paragraph para)
        {
            var sb = new StringBuilder();

            // Detectar si es un encabezado
            var style = para.ParagraphProperties?.ParagraphStyleId?.Val?.Value ?? "";
            bool isHeading = style.StartsWith("Heading", StringComparison.OrdinalIgnoreCase) ||
                             style.StartsWith("heading", StringComparison.OrdinalIgnoreCase);

            foreach (var run in para.Descendants<Run>())
            {
                foreach (var text in run.Descendants<Text>())
                {
                    sb.Append(text.Text);
                }
            }

            var lineText = sb.ToString();

            // Agregar marcador visual para encabezados
            if (isHeading && !string.IsNullOrWhiteSpace(lineText))
            {
                var level = style.Replace("Heading", "").Replace("heading", "").Trim();
                var prefix = level == "1" ? "## " : level == "2" ? "### " : "#### ";
                return prefix + lineText;
            }

            return lineText;
        }

        /// <summary>Obtiene el texto de una tabla en formato simple.</summary>
        private string GetTableText(Table table)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[TABLA]");

            foreach (var row in table.Descendants<TableRow>())
            {
                var cells = new List<string>();
                foreach (var cell in row.Descendants<TableCell>())
                {
                    var cellText = new StringBuilder();
                    foreach (var para in cell.Descendants<Paragraph>())
                    {
                        cellText.Append(GetParagraphText(para));
                    }
                    cells.Add(cellText.ToString().Trim());
                }
                sb.AppendLine(string.Join(" | ", cells));
            }

            sb.AppendLine("[FIN TABLA]");
            return sb.ToString();
        }

        // -----------------------------------------------------------------------
        // Guardado del documento
        // -----------------------------------------------------------------------

        /// <summary>
        /// Guarda el texto editado en el archivo Word original, reemplazando
        /// el cuerpo completo del documento con el nuevo texto.
        /// </summary>
        /// <param name="text">Texto a guardar.</param>
        public void SaveDocument(string text)
        {
            if (string.IsNullOrEmpty(CurrentFilePath))
                throw new InvalidOperationException("No hay ningún documento Word cargado.");

            SaveDocumentAs(text, CurrentFilePath);
        }

        /// <summary>
        /// Guarda el texto editado en un nuevo archivo Word (.docx).
        /// </summary>
        /// <param name="text">Texto a guardar.</param>
        /// <param name="newFilePath">Ruta del nuevo archivo de destino.</param>
        public void SaveDocumentAs(string text, string newFilePath)
            => SaveDocumentAs(text, newFilePath, updateCurrentFilePath: true);

        /// <summary>
        /// Guarda el texto editado en un nuevo archivo Word (.docx).
        /// Si updateCurrentFilePath es false, no actualiza CurrentFilePath (útil para conversiones a PDF temporales).
        /// </summary>
        /// <param name="text">Texto a guardar.</param>
        /// <param name="newFilePath">Ruta del nuevo archivo de destino.</param>
        /// <param name="updateCurrentFilePath">Si se debe asignar CurrentFilePath al nuevo archivo.</param>
        public void SaveDocumentAs(string text, string newFilePath, bool updateCurrentFilePath)
        {
            if (string.IsNullOrEmpty(CurrentFilePath))
                throw new InvalidOperationException("No hay ningún documento Word cargado como base.");

            // Si estamos guardando en un archivo distinto, copiamos el original
            // para preservar el formato, estilos, imágenes, etc.
            if (!string.Equals(CurrentFilePath, newFilePath, StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(CurrentFilePath, newFilePath, overwrite: true);
            }

            // Abrir el archivo en modo escritura y reemplazar el texto
            using var wordDoc = WordprocessingDocument.Open(newFilePath, isEditable: true);
            var body = wordDoc.MainDocumentPart?.Document?.Body;

            if (body == null)
                throw new InvalidOperationException("No se pudo acceder al cuerpo del documento.");

            // Limpiar el cuerpo del documento existente
            body.RemoveAllChildren();

            // Dividir el texto en líneas y crear párrafos
            var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            foreach (var line in lines)
            {
                var paragraph = CreateParagraph(line);
                body.AppendChild(paragraph);
            }

            // Guardar cambios
            wordDoc.MainDocumentPart!.Document.Save();

            // Actualizar la ruta si guardamos como nuevo archivo y se solicitó
            if (updateCurrentFilePath)
                CurrentFilePath = newFilePath;
        }

        /// <summary>
        /// Convierte un archivo .docx existente a PDF usando Microsoft Word (COM).
        /// Requiere que Microsoft Word esté instalado en el equipo.
        /// </summary>
        /// <param name="docxPath">Ruta del documento .docx existente.</param>
        /// <param name="pdfPath">Ruta destino para el PDF.</param>
        public void ConvertDocxToPdf(string docxPath, string pdfPath)
        {
            if (!File.Exists(docxPath))
                throw new FileNotFoundException("El archivo .docx a convertir no existe.", docxPath);

            // Intentar obtener la aplicación Word vía COM
            var wordType = Type.GetTypeFromProgID("Word.Application");
            if (wordType == null)
                throw new InvalidOperationException("Microsoft Word no está instalado en este equipo.");

            dynamic? wordApp = null;
            dynamic? documents = null;
            dynamic? doc = null;
            try
            {
                wordApp = Activator.CreateInstance(wordType);
                // dynamic facilita llamar a métodos COM sin referencia de ensamblado
                wordApp.Visible = false;
                documents = wordApp.Documents;
                doc = documents.Open(docxPath, ReadOnly: false, Visible: false);

                // Exportar como PDF: 17 = wdExportFormatPDF
                // Usamos ExportAsFixedFormat para conservar calidad
                doc.ExportAsFixedFormat(pdfPath, 17);

                // Cerrar documento sin guardar cambios adicionales
                doc.Close(false);
                wordApp.Quit(false);
            }
            finally
            {
                // Liberar objetos COM si existen
                try { if (doc != null) System.Runtime.InteropServices.Marshal.FinalReleaseComObject((object)doc); } catch { }
                try { if (documents != null) System.Runtime.InteropServices.Marshal.FinalReleaseComObject((object)documents); } catch { }
                try { if (wordApp != null) System.Runtime.InteropServices.Marshal.FinalReleaseComObject((object)wordApp); } catch { }
            }
        }

        /// <summary>
        /// Crea un elemento Paragraph de Open XML a partir de una línea de texto.
        /// Detecta encabezados por el prefijo ## / ### / ####.
        /// </summary>
        private Paragraph CreateParagraph(string line)
        {
            var para = new Paragraph();
            var props = new ParagraphProperties();
            string text = line;
            RunProperties? runProps = null;

            // Detectar encabezados (formato Markdown básico)
            if (line.StartsWith("## "))
            {
                props.ParagraphStyleId = new ParagraphStyleId { Val = "Heading1" };
                text = line.Substring(3);
                runProps = new RunProperties(new Bold());
            }
            else if (line.StartsWith("### "))
            {
                props.ParagraphStyleId = new ParagraphStyleId { Val = "Heading2" };
                text = line.Substring(4);
                runProps = new RunProperties(new Bold());
            }
            else if (line.StartsWith("#### "))
            {
                props.ParagraphStyleId = new ParagraphStyleId { Val = "Heading3" };
                text = line.Substring(5);
                runProps = new RunProperties(new Bold());
            }

            para.AppendChild(props);

            var run = new Run();
            if (runProps != null)
                run.AppendChild(runProps);

            var textElement = new Text(text)
            {
                Space = SpaceProcessingModeValues.Preserve
            };
            run.AppendChild(textElement);
            para.AppendChild(run);

            return para;
        }

        // -----------------------------------------------------------------------
        // Utilidades
        // -----------------------------------------------------------------------

        /// <summary>Valida que el archivo sea un .docx válido.</summary>
        public static bool IsValidDocx(string filePath)
        {
            try
            {
                if (!File.Exists(filePath)) return false;
                if (Path.GetExtension(filePath).ToLower() != ".docx") return false;

                using var doc = WordprocessingDocument.Open(filePath, false);
                return doc.MainDocumentPart?.Document?.Body != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Descarga / libera el documento actual.</summary>
        public void UnloadDocument()
        {
            CurrentFilePath = null;
        }
    }
}
