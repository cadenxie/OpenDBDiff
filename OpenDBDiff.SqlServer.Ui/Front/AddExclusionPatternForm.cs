using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.SqlServer.Schema.Options;
using OpenDBDiff.SqlServer.Ui.Util;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OpenDBDiff.SqlServer.Ui
{
    public partial class AddExclusionPatternForm : Form
    {
        private SqlOption sqlOption;
        private int indexFilter;

        public AddExclusionPatternForm(SqlOption sqlOption)
            : this(sqlOption, -1)
        { }

        public AddExclusionPatternForm(SqlOption sqlOption, int Index)
        {
            InitializeComponent();

            PopulateObjectTypeDropDownList();

            this.sqlOption = sqlOption;
            indexFilter = Index;
            if (indexFilter != -1)
            {
                txtFilter.Text = sqlOption.Filters.Items[indexFilter].FilterPattern;
                cboObjects.SelectedValue = sqlOption.Filters.Items[indexFilter].ObjectType;
            }
        }

        private void PopulateObjectTypeDropDownList()
        {
            var data = Enum.GetValues(typeof(ObjectType)).Cast<ObjectType>()
                .Select(ot => new { ObjectType = ot, Description = ObjectTypeDisplay.GetDescription(ot) })
                .OrderBy(a => a.Description)
                .ToList();

            cboObjects.DataSource = data;
            cboObjects.DisplayMember = "Description";
            cboObjects.ValueMember = "ObjectType";
        }

        private void CancelFormButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            if (cboObjects.SelectedItem == null)
            {
                MessageBox.Show(this, "所有字段均为必填项。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var fi = new SqlOptionFilterItem((ObjectType)Enum.Parse(typeof(ObjectType), cboObjects.SelectedValue.ToString(), true), txtFilter.Text);

            if (sqlOption.Filters.Items.Contains(fi))
            {
                MessageBox.Show(this, string.Format("名称排除列表中已存在文本“{0}”（类型“{1}”）的条目", fi.FilterPattern, ObjectTypeDisplay.GetDescription(fi.ObjectType)), "错误", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (indexFilter == -1)
                sqlOption.Filters.Items.Add(fi);
            else
            {
                sqlOption.Filters.Items[indexFilter].FilterPattern = fi.FilterPattern;
                sqlOption.Filters.Items[indexFilter].ObjectType = fi.ObjectType;
            }
            HandlerHelper.RaiseOnChange();

            this.Close();
        }
    }
}
