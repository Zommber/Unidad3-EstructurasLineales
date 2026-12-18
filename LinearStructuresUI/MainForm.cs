using LinearStructuresProject.Applications;

namespace LinearStructuresUI;

public sealed class MainForm : Form
{
    private readonly BrowserHistory _history = new();
    private readonly TextBox _addressInput = new();
    private readonly Label _currentPage = new();
    private readonly ListBox _backPages = new();
    private readonly ListBox _forwardPages = new();
    private readonly Label _pageCount = new();
    private readonly Label _status = new();

    public MainForm()
    {
        Text = "Historial de navegación con pilas";
        Width = 820;
        Height = 560;
        MinimumSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterScreen;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 6 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        Controls.Add(root);

        var title = new Label { Text = "Simulador de historial web", Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        root.Controls.Add(title, 0, 0);

        var inputRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        _addressInput.Dock = DockStyle.Fill;
        _addressInput.PlaceholderText = "Escribe una URL o nombre de página";
        var visitButton = CreateButton("Visitar");
        visitButton.Click += (_, _) => VisitPage();
        _addressInput.KeyDown += (_, eventArgs) => { if (eventArgs.KeyCode == Keys.Enter) { VisitPage(); eventArgs.SuppressKeyPress = true; } };
        inputRow.Controls.Add(_addressInput, 0, 0);
        inputRow.Controls.Add(visitButton, 1, 0);
        root.Controls.Add(inputRow, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        var backButton = CreateButton("← Regresar");
        backButton.Click += (_, _) => MoveBack();
        var forwardButton = CreateButton("Avanzar →");
        forwardButton.Click += (_, _) => MoveForward();
        var showButton = CreateButton("Consultar historial");
        showButton.Click += (_, _) => RefreshView("Historial actualizado.");
        var clearButton = CreateButton("Limpiar");
        clearButton.Click += (_, _) => ClearHistory();
        actions.Controls.AddRange(new Control[] { backButton, forwardButton, showButton, clearButton });
        root.Controls.Add(actions, 0, 2);

        var state = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(0, 18, 0, 0) };
        state.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        state.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        state.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        state.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        _currentPage.Dock = DockStyle.Fill;
        _currentPage.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        _currentPage.TextAlign = ContentAlignment.MiddleLeft;
        _backPages.Dock = DockStyle.Fill;
        _backPages.Font = new Font("Segoe UI", 12);
        _backPages.IntegralHeight = false;
        _forwardPages.Dock = DockStyle.Fill;
        _forwardPages.Font = new Font("Segoe UI", 12);
        _forwardPages.IntegralHeight = false;
        _pageCount.Dock = DockStyle.Fill;
        _pageCount.Font = new Font("Segoe UI", 10, FontStyle.Italic);
        _pageCount.TextAlign = ContentAlignment.MiddleLeft;
        state.Controls.Add(_currentPage, 0, 0);
        var backGroup = new GroupBox { Text = "Atrás (tope primero)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var forwardGroup = new GroupBox { Text = "Adelante (tope primero)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        backGroup.Controls.Add(_backPages);
        forwardGroup.Controls.Add(_forwardPages);
        state.Controls.Add(backGroup, 0, 1);
        state.Controls.Add(forwardGroup, 0, 2);
        state.Controls.Add(_pageCount, 0, 3);
        root.Controls.Add(state, 0, 3);

        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.ForeColor = Color.DarkSlateGray;
        root.Controls.Add(_status, 0, 4);
        root.Controls.Add(new Label { Text = "Las pilas muestran primero el tope (LIFO).", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gray }, 0, 5);
        RefreshView("Listo.");
    }

    private static Button CreateButton(string text) => new() { Text = text, AutoSize = true, Height = 36, Margin = new Padding(0, 0, 8, 0), Font = new Font("Segoe UI", 10) };

    private void VisitPage()
    {
        try { _history.Visit(_addressInput.Text); _addressInput.Clear(); RefreshView("Página visitada."); }
        catch (ArgumentException exception) { RefreshView(exception.Message); }
    }

    private void MoveBack() => RefreshView(_history.Back() ? "Se regresó a la página anterior." : "No existen páginas anteriores.");
    private void MoveForward() => RefreshView(_history.Forward() ? "Se avanzó a la página siguiente." : "No existen páginas siguientes.");

    private void ClearHistory()
    {
        _history.Clear();
        RefreshView("Historial limpiado.");
    }

    private void RefreshView(string message)
    {
        _currentPage.Text = $"Página actual: {_history.Current ?? "(ninguna)"}";
        LoadStack(_backPages, _history.BackPages);
        LoadStack(_forwardPages, _history.ForwardPages);
        _pageCount.Text = $"Páginas almacenadas: {_history.StoredPageCount}";
        _status.Text = message;
    }

    private static void LoadStack(ListBox list, string[] pages)
    {
        list.BeginUpdate();
        list.Items.Clear();
        if (pages.Length == 0) list.Items.Add("(vacía)");
        else list.Items.AddRange(pages);
        list.EndUpdate();
    }
}
