partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private void InitializeComponent()
    {
        listBoxNotes = new ListBox();
        tableLayoutNote = new TableLayoutPanel();
        labelTitle = new Label();
        textBoxTitle = new TextBox();
        labelNote = new Label();
        richTextBoxNote = new RichTextBox();
        checkedListBoxTodos = new CheckedListBox();
        checkBoxTodos = new CheckBox();
        textBoxTodoTitle = new TextBox();
        buttonAddTodo = new Button();
        buttonDeleteTodo = new Button();
        buttonDeleteNote = new Button();
        buttonAddNote = new Button();
        tableLayoutNote.SuspendLayout();
        SuspendLayout();
        // 
        // listViewNotes
        // 
        listBoxNotes.Location = new Point(12, 6);
        listBoxNotes.Name = "listBoxNotes";
        listBoxNotes.Size = new Size(233, 520);
        listBoxNotes.TabIndex = 0;
        // 
        // tableLayoutNote
        // 
        tableLayoutNote.ColumnCount = 2;
        tableLayoutNote.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutNote.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutNote.Controls.Add(labelTitle, 0, 0);
        tableLayoutNote.Controls.Add(textBoxTitle, 1, 0);
        tableLayoutNote.Controls.Add(labelNote, 0, 1);
        tableLayoutNote.Controls.Add(richTextBoxNote, 1, 1);
        tableLayoutNote.Location = new Point(251, 6);
        tableLayoutNote.Name = "tableLayoutNote";
        tableLayoutNote.RowCount = 2;
        tableLayoutNote.RowStyles.Add(new RowStyle(SizeType.Percent, 19.2156868F));
        tableLayoutNote.RowStyles.Add(new RowStyle(SizeType.Percent, 80.78432F));
        tableLayoutNote.Size = new Size(469, 255);
        tableLayoutNote.TabIndex = 1;
        // 
        // labelTitle
        // 
        labelTitle.AutoSize = true;
        labelTitle.Location = new Point(3, 0);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(44, 25);
        labelTitle.TabIndex = 0;
        labelTitle.Text = "Titel";
        // 
        // textBoxTitle
        // 
        textBoxTitle.Location = new Point(237, 3);
        textBoxTitle.MaxLength = 20;
        textBoxTitle.Name = "textBoxTitle";
        textBoxTitle.Size = new Size(229, 31);
        textBoxTitle.TabIndex = 1;
        // 
        // labelNote
        // 
        labelNote.AutoSize = true;
        labelNote.Location = new Point(3, 49);
        labelNote.Name = "labelNote";
        labelNote.Size = new Size(54, 25);
        labelNote.TabIndex = 2;
        labelNote.Text = "Notiz";
        // 
        // richTextBoxNote
        // 
        richTextBoxNote.BorderStyle = BorderStyle.None;
        richTextBoxNote.Location = new Point(237, 52);
        richTextBoxNote.Name = "richTextBoxNote";
        richTextBoxNote.Size = new Size(229, 200);
        richTextBoxNote.TabIndex = 3;
        richTextBoxNote.Text = "";
        // 
        // checkedListBoxTodos
        // 
        checkedListBoxTodos.FormattingEnabled = true;
        checkedListBoxTodos.Location = new Point(254, 353);
        checkedListBoxTodos.Name = "checkedListBoxTodos";
        checkedListBoxTodos.Size = new Size(463, 116);
        checkedListBoxTodos.TabIndex = 2;
        // 
        // checkBoxTodos
        // 
        checkBoxTodos.AutoSize = true;
        checkBoxTodos.Location = new Point(254, 276);
        checkBoxTodos.Name = "checkBoxTodos";
        checkBoxTodos.Size = new Size(117, 29);
        checkBoxTodos.TabIndex = 3;
        checkBoxTodos.Text = "Mit Todos";
        checkBoxTodos.UseVisualStyleBackColor = true;
        checkBoxTodos.CheckedChanged += checkBoxTodos_CheckedChanged;
        // 
        // textBoxTodoTitle
        // 
        textBoxTodoTitle.Location = new Point(254, 311);
        textBoxTodoTitle.Name = "textBoxTodoTitle";
        textBoxTodoTitle.Size = new Size(316, 31);
        textBoxTodoTitle.TabIndex = 4;
        // 
        // buttonAddTodo
        // 
        buttonAddTodo.Location = new Point(590, 309);
        buttonAddTodo.Name = "buttonAddTodo";
        buttonAddTodo.Size = new Size(127, 34);
        buttonAddTodo.TabIndex = 5;
        buttonAddTodo.Text = "Neu Todo";
        buttonAddTodo.UseVisualStyleBackColor = true;
        // 
        // buttonDeleteTodo
        // 
        buttonDeleteTodo.Location = new Point(590, 491);
        buttonDeleteTodo.Name = "buttonDeleteTodo";
        buttonDeleteTodo.Size = new Size(127, 34);
        buttonDeleteTodo.TabIndex = 6;
        buttonDeleteTodo.Text = "Todo löschen";
        buttonDeleteTodo.UseVisualStyleBackColor = true;
        // 
        // buttonDeleteNote
        // 
        buttonDeleteNote.Location = new Point(118, 539);
        buttonDeleteNote.Name = "buttonDeleteNote";
        buttonDeleteNote.Size = new Size(127, 34);
        buttonDeleteNote.TabIndex = 7;
        buttonDeleteNote.Text = "Notiz löschen";
        buttonDeleteNote.UseVisualStyleBackColor = true;
        buttonDeleteNote.Click += buttonDeleteNote_Click;
        // 
        // buttonAddNote
        // 
        buttonAddNote.Location = new Point(11, 538);
        buttonAddNote.Name = "buttonAddNote";
        buttonAddNote.Size = new Size(101, 34);
        buttonAddNote.TabIndex = 8;
        buttonAddNote.Text = "Neu Notiz";
        buttonAddNote.UseVisualStyleBackColor = true;
        buttonAddNote.Click += buttonAddNote_Click;
        // 
        // Form1
        // 
        ClientSize = new Size(742, 594);
        Controls.Add(buttonAddNote);
        Controls.Add(buttonDeleteNote);
        Controls.Add(buttonDeleteTodo);
        Controls.Add(buttonAddTodo);
        Controls.Add(textBoxTodoTitle);
        Controls.Add(checkBoxTodos);
        Controls.Add(checkedListBoxTodos);
        Controls.Add(tableLayoutNote);
        Controls.Add(listBoxNotes);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NoteCommander";
        tableLayoutNote.ResumeLayout(false);
        tableLayoutNote.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private ListBox listBoxNotes;
    private TableLayoutPanel tableLayoutNote;
    private Label labelTitle;
    private TextBox textBoxTitle;
    private Label labelNote;
    private RichTextBox richTextBoxNote;
    private CheckedListBox checkedListBoxTodos;
    private CheckBox checkBoxTodos;
    private TextBox textBoxTodoTitle;
    private Button buttonAddTodo;
    private Button buttonDeleteTodo;
    private Button buttonDeleteNote;
    private Button buttonAddNote;
}
