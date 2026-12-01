namespace MusicFestivalManagement
{
    internal partial class FestivalForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.ComboBox roleComboBox;
        private System.Windows.Forms.ComboBox filterComboBox;
        private System.Windows.Forms.ComboBox employmentComboBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox telephoneTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox vendorTextBox;
        private System.Windows.Forms.NumericUpDown amountInput;
        private System.Windows.Forms.NumericUpDown hoursInput;
        private System.Windows.Forms.NumericUpDown lookupIDInput;
        private System.Windows.Forms.CheckedListBox selectionsList;
        private System.Windows.Forms.DataGridView peopleGrid;
        private System.Windows.Forms.Label editorTitle;
        private System.Windows.Forms.Label amountLabel;
        private System.Windows.Forms.Label selectionsLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button deleteButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // set up the form controls and layout
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            roleComboBox = CreateComboBox("roleComboBox", new string[] { "Performer", "Crew", "Vendor" });
            filterComboBox = CreateComboBox("filterComboBox", new string[] { "All", "Performer", "Crew", "Vendor" });
            employmentComboBox = CreateComboBox("employmentComboBox", new string[] { "FullTime", "PartTime" });
            nameTextBox = CreateTextBox("nameTextBox", 150);
            telephoneTextBox = CreateTextBox("telephoneTextBox", 30);
            emailTextBox = CreateTextBox("emailTextBox", 254);
            vendorTextBox = CreateTextBox("vendorTextBox", 150);
            amountInput = new System.Windows.Forms.NumericUpDown();
            amountInput.Name = "amountInput";
            amountInput.DecimalPlaces = 2;
            amountInput.Maximum = 99999999.99m;
            amountInput.Dock = System.Windows.Forms.DockStyle.Fill;
            hoursInput = new System.Windows.Forms.NumericUpDown();
            hoursInput.Name = "hoursInput";
            hoursInput.Maximum = 168;
            hoursInput.Dock = System.Windows.Forms.DockStyle.Fill;
            lookupIDInput = new System.Windows.Forms.NumericUpDown();
            lookupIDInput.Name = "lookupIDInput";
            lookupIDInput.Maximum = int.MaxValue;
            lookupIDInput.Value = 1;
            lookupIDInput.Width = 100;
            selectionsList = new System.Windows.Forms.CheckedListBox();
            selectionsList.Name = "selectionsList";
            selectionsList.CheckOnClick = true;
            selectionsList.IntegralHeight = false;
            selectionsList.Dock = System.Windows.Forms.DockStyle.Fill;
            selectionsList.AccessibleName = "Genres or product categories";
            editorTitle = CreateLabel("NEW RECORD");
            editorTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            amountLabel = CreateLabel("Fee");
            selectionsLabel = CreateLabel("Genres");
            selectionsLabel.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            selectionsLabel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            countLabel = CreateLabel("0 record(s)");
            countLabel.AutoSize = true;
            countLabel.Margin = new System.Windows.Forms.Padding(12, 6, 0, 0);
            statusLabel = CreateLabel("Ready. Start XAMPP MySQL and import the SQL setup scripts before loading records.");
            statusLabel.Name = "statusLabel";
            statusLabel.AutoEllipsis = true;
            statusLabel.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            statusLabel.BackColor = System.Drawing.Color.FromArgb(237, 243, 249);
            statusLabel.AccessibleName = "Operation status";
            saveButton = CreateButton("saveButton", "Add record");
            saveButton.Width = 122;
            saveButton.Click += btnSave_Click;
            deleteButton = CreateButton("deleteButton", "Delete");
            deleteButton.Click += btnDelete_Click;
            System.Windows.Forms.Button newButton = CreateButton("newButton", "New");
            newButton.Click += btnNew_Click;
            System.Windows.Forms.Button refreshButton = CreateButton("refreshButton", "Refresh / Filter");
            refreshButton.Width = 132;
            refreshButton.Click += btnRefresh_Click;
            System.Windows.Forms.Button loadButton = CreateButton("loadButton", "Load by ID");
            loadButton.Width = 112;
            loadButton.Click += btnLoad_Click;

            peopleGrid = new System.Windows.Forms.DataGridView();
            peopleGrid.Name = "peopleGrid";
            peopleGrid.AccessibleName = "Festival records";
            peopleGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            peopleGrid.ReadOnly = true;
            peopleGrid.AllowUserToAddRows = false;
            peopleGrid.AllowUserToDeleteRows = false;
            peopleGrid.AllowUserToResizeRows = false;
            peopleGrid.MultiSelect = false;
            peopleGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            peopleGrid.RowHeadersVisible = false;
            peopleGrid.BackgroundColor = System.Drawing.Color.White;
            peopleGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            peopleGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            peopleGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            peopleGrid.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            peopleGrid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(3);
            peopleGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            peopleGrid.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(2);
            AddGridColumn("personID", "ID", 45);
            AddGridColumn("role", "Role", 75);
            AddGridColumn("name", "Name", 100);
            AddGridColumn("telephone", "Telephone", 100);
            AddGridColumn("email", "Email", 150);
            AddGridColumn("details", "Role details", 210);
            peopleGrid.SelectionChanged += PeopleGrid_SelectionChanged;

            System.Windows.Forms.TableLayoutPanel editor = new System.Windows.Forms.TableLayoutPanel();
            editor.Dock = System.Windows.Forms.DockStyle.Top;
            editor.AutoSize = true;
            editor.ColumnCount = 2;
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            editor.Controls.Add(editorTitle, 0, 0);
            editor.SetColumnSpan(editorTitle, 2);
            editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            AddEditorRow(editor, 1, CreateLabel("Role"), roleComboBox, 36);
            AddEditorRow(editor, 2, CreateLabel("Contact name"), nameTextBox, 36);
            AddEditorRow(editor, 3, CreateLabel("Telephone"), telephoneTextBox, 36);
            AddEditorRow(editor, 4, CreateLabel("Email"), emailTextBox, 36);
            AddEditorRow(editor, 5, amountLabel, amountInput, 36);
            AddEditorRow(editor, 6, CreateLabel("Employment"), employmentComboBox, 36);
            AddEditorRow(editor, 7, CreateLabel("Weekly hours"), hoursInput, 36);
            AddEditorRow(editor, 8, CreateLabel("Vendor / stall"), vendorTextBox, 36);
            AddEditorRow(editor, 9, selectionsLabel, selectionsList, 146);
            System.Windows.Forms.Label hint = CreateLabel("Select at least one genre/category. Crew: FullTime 25-40 hours; PartTime 1-24 hours.");
            editor.Controls.Add(hint, 0, 10);
            editor.SetColumnSpan(hint, 2);
            editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            System.Windows.Forms.FlowLayoutPanel editorButtons = new System.Windows.Forms.FlowLayoutPanel();
            editorButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            editorButtons.Controls.Add(newButton);
            editorButtons.Controls.Add(saveButton);
            editorButtons.Controls.Add(deleteButton);
            editor.Controls.Add(editorButtons, 0, 11);
            editor.SetColumnSpan(editorButtons, 2);
            editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));

            System.Windows.Forms.Panel editorPanel = new System.Windows.Forms.Panel();
            editorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            editorPanel.AutoScroll = true;
            editorPanel.Padding = new System.Windows.Forms.Padding(8);
            editorPanel.Controls.Add(editor);
            System.Windows.Forms.FlowLayoutPanel filterBar = new System.Windows.Forms.FlowLayoutPanel();
            filterBar.Dock = System.Windows.Forms.DockStyle.Fill;
            filterComboBox.Dock = System.Windows.Forms.DockStyle.None;
            filterComboBox.Width = 120;
            filterBar.Controls.Add(filterComboBox);
            filterBar.Controls.Add(refreshButton);
            filterBar.Controls.Add(countLabel);
            System.Windows.Forms.FlowLayoutPanel lookupBar = new System.Windows.Forms.FlowLayoutPanel();
            lookupBar.Dock = System.Windows.Forms.DockStyle.Fill;
            System.Windows.Forms.Label lookupLabel = CreateLabel("PersonID:");
            lookupLabel.AutoSize = true;
            lookupLabel.Margin = new System.Windows.Forms.Padding(3, 6, 8, 0);
            lookupBar.Controls.Add(lookupLabel);
            lookupBar.Controls.Add(lookupIDInput);
            lookupBar.Controls.Add(loadButton);
            System.Windows.Forms.TableLayoutPanel records = new System.Windows.Forms.TableLayoutPanel();
            records.Dock = System.Windows.Forms.DockStyle.Fill;
            records.ColumnCount = 1;
            records.RowCount = 4;
            records.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            records.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            records.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            records.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            records.Controls.Add(filterBar, 0, 0);
            records.Controls.Add(lookupBar, 0, 1);
            records.Controls.Add(peopleGrid, 0, 2);
            records.Controls.Add(CreateLabel("Select a row to edit it, or load a PersonID. Click New to add a record."), 0, 3);
            System.Windows.Forms.TableLayoutPanel workspace = new System.Windows.Forms.TableLayoutPanel();
            workspace.Dock = System.Windows.Forms.DockStyle.Fill;
            workspace.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            workspace.ColumnCount = 2;
            workspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 410F));
            workspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            workspace.Controls.Add(editorPanel, 0, 0);
            workspace.Controls.Add(records, 1, 0);
            System.Windows.Forms.Label heading = CreateLabel("MUSIC FESTIVAL  /  PEOPLE & PARTNERS");
            heading.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            heading.Padding = new System.Windows.Forms.Padding(20, 12, 0, 10);
            heading.ForeColor = System.Drawing.Color.FromArgb(28, 56, 91);
            System.Windows.Forms.TableLayoutPanel layout = new System.Windows.Forms.TableLayoutPanel();
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(workspace, 0, 1);
            layout.Controls.Add(statusLabel, 0, 2);

            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            ClientSize = new System.Drawing.Size(1280, 790);
            MinimumSize = new System.Drawing.Size(1140, 800);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Music Festival Management - Windows Forms";
            BackColor = System.Drawing.Color.White;
            Controls.Add(layout);
            Shown += FestivalForm_Shown;
            roleComboBox.SelectedIndexChanged += RoleComboBox_SelectedIndexChanged;
            filterComboBox.SelectedIndex = 0;
        }

        private System.Windows.Forms.Label CreateLabel(string text)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = text;
            label.UseMnemonic = false;
            label.Dock = System.Windows.Forms.DockStyle.Fill;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            return label;
        }

        private System.Windows.Forms.TextBox CreateTextBox(string name, int maximumLength)
        {
            System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
            textBox.Name = name;
            textBox.AccessibleName = name;
            textBox.MaxLength = maximumLength;
            textBox.Dock = System.Windows.Forms.DockStyle.Fill;
            return textBox;
        }

        private System.Windows.Forms.ComboBox CreateComboBox(string name, string[] values)
        {
            System.Windows.Forms.ComboBox comboBox = new System.Windows.Forms.ComboBox();
            comboBox.Name = name;
            comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox.Items.AddRange(values);
            comboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            return comboBox;
        }

        private System.Windows.Forms.Button CreateButton(string name, string text)
        {
            System.Windows.Forms.Button button = new System.Windows.Forms.Button();
            button.Name = name;
            button.Text = text;
            button.Size = new System.Drawing.Size(92, 32);
            button.UseVisualStyleBackColor = true;
            return button;
        }

        private void AddEditorRow(System.Windows.Forms.TableLayoutPanel table, int row,
                                  System.Windows.Forms.Label label, System.Windows.Forms.Control input, int height)
        {
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, height));
            table.Controls.Add(label, 0, row);
            table.Controls.Add(input, 1, row);
        }

        private void AddGridColumn(string name, string heading, int weight)
        {
            System.Windows.Forms.DataGridViewTextBoxColumn column = new System.Windows.Forms.DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = heading;
            column.FillWeight = weight;
            column.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            peopleGrid.Columns.Add(column);
        }
    }
}
