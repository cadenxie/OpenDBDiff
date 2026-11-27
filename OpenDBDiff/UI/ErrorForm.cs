using OpenDBDiff.Front.Extensions;
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OpenDBDiff.UI
{
    public partial class ErrorForm : Form
    {
        private static Regex ExtractBuildPathRegex = new Regex($@"\s+at OpenDBDiff.Front.{nameof(ErrorForm)}.{nameof(GetBuildPath)}\(\) in (.*\\)OpenDBDiff\\Front\\ErrorForm.cs", RegexOptions.Compiled);
        private static Regex SystemExceptionsRegex = new Regex(@"\s+at System\.[^\r\n]+\r\n", RegexOptions.Compiled);
        private string ErrorInformation;
        private Exception Exception;
        private string SearchTerm;

        public ErrorForm()
        {
            InitializeComponent();
        }

        public ErrorForm(Exception ex) : this()
        {
            Exception = ex;
            LoadException(ex);
        }

        public void LoadException(Exception ex)
        {
            var exceptions = ex.FlattenHierarchy();
            var exceptionMessages = exceptions.Select(e => e.Message).ToList();
            var distinctMessages = exceptionMessages
                .Distinct()
                .OrderByDescending(m => exceptionMessages.IndexOf(m));

            var exceptionErrorMessage = new StringBuilder();
            exceptionErrorMessage.Append(this.Text);

            foreach (var message in distinctMessages.Skip(1))
                exceptionErrorMessage.Append($"\r\n{message}");

            var mostInnerException = exceptions.Last();

            string stackTrace = string.Empty;
            if (mostInnerException.StackTrace != null)
            {
                stackTrace = mostInnerException
                    .StackTrace;

                var buildPath = GetBuildPath();
                if (!string.IsNullOrEmpty(buildPath))
                    stackTrace = stackTrace.Replace(buildPath, string.Empty);

                stackTrace = SystemExceptionsRegex.Replace(stackTrace, string.Empty);
            }

            exceptionErrorMessage.Append($"\r\n{mostInnerException.GetType().Name}: {mostInnerException.Message}\r\n{stackTrace}");

            //var ignoreChunks = new System.Text.RegularExpressions.Regex(@": \[[^\)]*\)|\.\.\.\)|\'[^\']*\'|\([^\)]*\)|\" + '"' + @"[^\" + '"' + @"]*\" + '"' + @"|Source|Destination");

            int queryMaxLength = 280; //Bug in Github for searching issues? Q max length is 280
            var queryString = new StringBuilder();
            string orOperator = " OR ";
            foreach (var message in distinctMessages)
            {
                var roomLeft = queryMaxLength - queryString.Length;
                if (roomLeft > (orOperator.Length + 2 + message.Length))
                {
                    if (queryString.Length > 0)
                    {
                        queryString.Append(orOperator);
                    }
                    queryString.Append("\"");
                    queryString.Append(message);
                    queryString.Append("\"");
                }
            }
            string searchHash = GenerateHash(queryString.ToString());

            exceptionErrorMessage.AppendFormat("\r\n\r\n{0}", searchHash);

            ErrorInformation = string.Join("\r\n",
                "1.  要报告错误，请先在 Github issues 中搜索，确认该问题是否已被报告。",
                "2a. 如果没有相关 issue，请点击“New issue”并将错误详情粘贴到 issue 正文中。",
                "    要复制错误信息，请点击“复制错误”按钮",
                "    （至少也请把详情通过邮件发送至 opendbdiff@gmail.com）",
                "",
                "2b. 如果已有相关 issue，但你的情况有所不同，请在下面留下附带详情的评论。",
                "",
                "•   如果可能，请附带一个创建这两个数据库的 SQL 脚本，",
                "    只包含复现问题所必需的最少内容。",
                ""
            ).Trim() + "\r\n\r\n" + exceptionErrorMessage.ToString();
            SearchTerm = queryString.ToString();

            this.ErrorInformationTextBox.Text = ErrorInformation;
        }

        private static string GenerateHash(string queryString)
        {
            var searchableErrorBytes = Encoding.UTF8.GetBytes(queryString);
            searchableErrorBytes = new System.Security.Cryptography.MD5CryptoServiceProvider().ComputeHash(searchableErrorBytes);
            var searchHash = BitConverter.ToString(searchableErrorBytes).Replace("-", String.Empty);
            return searchHash;
        }

        private static string GetBuildPath()
        {
            try
            {
                throw new Exception("dummy");
            }
            catch (Exception ex)
            {
                var match = ExtractBuildPathRegex.Match(ex.StackTrace);
                if (match.Success)
                    return match.Groups[1].Value;
                else
                    return string.Empty;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(ErrorInformation);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "复制错误信息到剪贴板时出错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFindIssue_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://github.com/OpenDBDiff/OpenDBDiff/issues?q=is%3Aissue+" + Uri.EscapeDataString(SearchTerm));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "在 Github issues 中搜索该错误时出错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ErrorForm_Load(object sender, EventArgs e)
        {
            this.ErrorInformationTextBox.Text = ErrorInformation;
        }

        private void ReportIssueButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "您是否已在 Github 上搜索，以确认该错误尚未被报告？", "已搜索 Github", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                try
                {
                    System.Diagnostics.Process.Start("https://github.com/OpenDBDiff/OpenDBDiff/issues/new");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "创建新的 Github issue 时出错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
