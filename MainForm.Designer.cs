// ─────────────────────────────────────────────────────────────────────────────
// Archivo generado por el diseñador — MainForm.Designer.cs
// ─────────────────────────────────────────────────────────────────────────────
namespace VisorEditorDocumentos
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null!;

        // ── Controles declarados ──────────────────────────────────────────────
        private System.Windows.Forms.Panel       panelToolbar;
        private System.Windows.Forms.Panel       panelPdfNav;
        private System.Windows.Forms.Panel       panelContent;
        private System.Windows.Forms.Panel       panelStatus;

        // Botones de la barra de herramientas
        private System.Windows.Forms.Button      btnOpen;
        private System.Windows.Forms.Button      btnSave;
        private System.Windows.Forms.Button      btnSaveAs;
        private System.Windows.Forms.Label       lblFileName;
        private System.Windows.Forms.ToolTip     toolTip;

        // Navegación PDF
        private System.Windows.Forms.Button      btnFirst;
        private System.Windows.Forms.Button      btnPrev;
        private System.Windows.Forms.Button      btnNext;
        private System.Windows.Forms.Button      btnLast;
        private System.Windows.Forms.Button      btnZoomIn;
        private System.Windows.Forms.Button      btnZoomOut;
        private System.Windows.Forms.Label       lblPageInfo;
        private System.Windows.Forms.Label       lblZoomInfo;

        // Barra de estado
        private System.Windows.Forms.Label       lblStatus;

        // ── Dispose ───────────────────────────────────────────────────────────
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        // ── InitializeComponent ───────────────────────────────────────────────
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip    = new System.Windows.Forms.ToolTip(components);

            // ── Instanciar controles ──────────────────────────────────────────
            panelToolbar = new System.Windows.Forms.Panel();
            panelPdfNav  = new System.Windows.Forms.Panel();
            panelContent = new System.Windows.Forms.Panel();
            panelStatus  = new System.Windows.Forms.Panel();

            btnOpen   = new System.Windows.Forms.Button();
            btnSave   = new System.Windows.Forms.Button();
            btnSaveAs = new System.Windows.Forms.Button();
            lblFileName = new System.Windows.Forms.Label();

            btnFirst   = new System.Windows.Forms.Button();
            btnPrev    = new System.Windows.Forms.Button();
            btnNext    = new System.Windows.Forms.Button();
            btnLast    = new System.Windows.Forms.Button();
            btnZoomOut = new System.Windows.Forms.Button();
            btnZoomIn  = new System.Windows.Forms.Button();
            lblPageInfo = new System.Windows.Forms.Label();
            lblZoomInfo = new System.Windows.Forms.Label();

            lblStatus = new System.Windows.Forms.Label();

            // ── Suspender layout para añadir controles sin flicker ────────────
            SuspendLayout();
            panelToolbar.SuspendLayout();
            panelPdfNav.SuspendLayout();
            panelStatus.SuspendLayout();

            // =================================================================
            // FORMULARIO PRINCIPAL
            // =================================================================
            Text            = "Visor y Editor de Documentos";
            Size            = new System.Drawing.Size(1200, 780);
            MinimumSize     = new System.Drawing.Size(800, 500);
            StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            AllowDrop       = true;
            AutoScaleMode   = System.Windows.Forms.AutoScaleMode.Font;

            // =================================================================
            // BARRA DE HERRAMIENTAS (superior)
            // =================================================================
            panelToolbar.Dock    = System.Windows.Forms.DockStyle.Top;
            panelToolbar.Height  = 52;
            panelToolbar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);

            // Botón Abrir
            btnOpen.Text   = "📂  Abrir Documento";
            btnOpen.Width  = 160;
            btnOpen.Height = 34;
            btnOpen.Location = new System.Drawing.Point(8, 9);
            toolTip.SetToolTip(btnOpen, "Abrir un archivo PDF o Word (.docx)");
            btnOpen.Click += btnOpen_Click;

            // Botón Guardar
            btnSave.Text   = "💾  Guardar";
            btnSave.Width  = 110;
            btnSave.Height = 34;
            btnSave.Location = new System.Drawing.Point(178, 9);
            toolTip.SetToolTip(btnSave, "Guardar cambios en el archivo actual");
            btnSave.Click += btnSave_Click;

            // Botón Guardar Como
            btnSaveAs.Text   = "📄  Guardar Como";
            btnSaveAs.Width  = 140;
            btnSaveAs.Height = 34;
            btnSaveAs.Location = new System.Drawing.Point(298, 9);
            toolTip.SetToolTip(btnSaveAs, "Guardar el documento como un nuevo archivo DOCX");
            btnSaveAs.Click += btnSaveAs_Click;

            // Etiqueta nombre de archivo
            lblFileName.Text      = "Ningún archivo abierto";
            lblFileName.AutoSize  = false;
            lblFileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblFileName.Location  = new System.Drawing.Point(450, 9);
            lblFileName.Size      = new System.Drawing.Size(700, 34);
            lblFileName.Font      = new System.Drawing.Font("Segoe UI", 9.5f,
                System.Drawing.FontStyle.Italic);

            panelToolbar.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                btnOpen, btnSave, btnSaveAs, lblFileName
            });

            // =================================================================
            // BARRA DE NAVEGACIÓN PDF (debajo de toolbar)
            // =================================================================
            panelPdfNav.Dock    = System.Windows.Forms.DockStyle.Top;
            panelPdfNav.Height  = 44;
            panelPdfNav.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            panelPdfNav.Visible = false;

            int navY = 7;

            // Botón primera página
            btnFirst.Text     = "⏮";
            btnFirst.Size     = new System.Drawing.Size(36, 30);
            btnFirst.Location = new System.Drawing.Point(8, navY);
            toolTip.SetToolTip(btnFirst, "Primera página");
            btnFirst.Click   += btnFirst_Click;

            // Botón página anterior
            btnPrev.Text     = "◀";
            btnPrev.Size     = new System.Drawing.Size(36, 30);
            btnPrev.Location = new System.Drawing.Point(48, navY);
            toolTip.SetToolTip(btnPrev, "Página anterior");
            btnPrev.Click   += btnPrev_Click;

            // Info de página
            lblPageInfo.Text      = "Página 0 / 0";
            lblPageInfo.AutoSize  = false;
            lblPageInfo.Size      = new System.Drawing.Size(130, 30);
            lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblPageInfo.Location  = new System.Drawing.Point(88, navY);
            lblPageInfo.Font      = new System.Drawing.Font("Segoe UI", 9f);

            // Botón siguiente página
            btnNext.Text     = "▶";
            btnNext.Size     = new System.Drawing.Size(36, 30);
            btnNext.Location = new System.Drawing.Point(222, navY);
            toolTip.SetToolTip(btnNext, "Siguiente página");
            btnNext.Click   += btnNext_Click;

            // Botón última página
            btnLast.Text     = "⏭";
            btnLast.Size     = new System.Drawing.Size(36, 30);
            btnLast.Location = new System.Drawing.Point(262, navY);
            toolTip.SetToolTip(btnLast, "Última página");
            btnLast.Click   += btnLast_Click;

            // Separador (Label vacío)
            var lblSep = new System.Windows.Forms.Label
            {
                Text     = "|",
                Size     = new System.Drawing.Size(16, 30),
                Location = new System.Drawing.Point(306, navY),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
            };

            // Botón Zoom Out
            btnZoomOut.Text     = "🔍 −";
            btnZoomOut.Size     = new System.Drawing.Size(60, 30);
            btnZoomOut.Location = new System.Drawing.Point(325, navY);
            toolTip.SetToolTip(btnZoomOut, "Reducir zoom");
            btnZoomOut.Click   += btnZoomOut_Click;

            // Info de Zoom
            lblZoomInfo.Text      = "100%";
            lblZoomInfo.AutoSize  = false;
            lblZoomInfo.Size      = new System.Drawing.Size(55, 30);
            lblZoomInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblZoomInfo.Location  = new System.Drawing.Point(388, navY);
            lblZoomInfo.Font      = new System.Drawing.Font("Segoe UI", 9f);

            // Botón Zoom In
            btnZoomIn.Text     = "🔍 +";
            btnZoomIn.Size     = new System.Drawing.Size(60, 30);
            btnZoomIn.Location = new System.Drawing.Point(446, navY);
            toolTip.SetToolTip(btnZoomIn, "Aumentar zoom");
            btnZoomIn.Click   += btnZoomIn_Click;

            panelPdfNav.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                btnFirst, btnPrev, lblPageInfo, btnNext, btnLast,
                lblSep, btnZoomOut, lblZoomInfo, btnZoomIn
            });

            // =================================================================
            // PANEL PRINCIPAL DE CONTENIDO
            // =================================================================
            panelContent.Dock    = System.Windows.Forms.DockStyle.Fill;
            panelContent.Padding = new System.Windows.Forms.Padding(0);

            // =================================================================
            // BARRA DE ESTADO (inferior)
            // =================================================================
            panelStatus.Dock   = System.Windows.Forms.DockStyle.Bottom;
            panelStatus.Height = 26;
            panelStatus.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);

            lblStatus.Text      = "Bienvenido. Haga clic en 'Abrir Documento' para comenzar.";
            lblStatus.Dock      = System.Windows.Forms.DockStyle.Fill;
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblStatus.Padding   = new System.Windows.Forms.Padding(8, 0, 0, 0);
            lblStatus.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(160, 160, 160);

            panelStatus.Controls.Add(lblStatus);

            // =================================================================
            // AGREGAR CONTROLES AL FORMULARIO (orden importa para Dock)
            // =================================================================
            Controls.Add(panelContent);   // Fill — va antes que Top y Bottom
            Controls.Add(panelPdfNav);    // Top
            Controls.Add(panelToolbar);   // Top
            Controls.Add(panelStatus);    // Bottom

            // ── Reanudar layout ───────────────────────────────────────────────
            panelToolbar.ResumeLayout(false);
            panelPdfNav.ResumeLayout(false);
            panelStatus.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
