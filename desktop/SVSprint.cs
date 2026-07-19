using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("SV Sprint")]
[assembly: System.Reflection.AssemblyDescription("SystemVerilog desktop learning playground")]
[assembly: System.Reflection.AssemblyCompany("SV Sprint")]
[assembly: System.Reflection.AssemblyProduct("SV Sprint")]
[assembly: System.Reflection.AssemblyCopyright("Copyright 2026")]
[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]

namespace SVSprint
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal enum ExerciseKind
    {
        Choice,
        Fill,
        Code
    }

    internal sealed class Exercise
    {
        public string Id;
        public ExerciseKind Kind;
        public string Title;
        public string TitleEn;
        public string Prompt;
        public string PromptEn;
        public string[] Options;
        public string[] OptionsEn;
        public int CorrectIndex;
        public string[] Answers;
        public string Explanation;
        public string ExplanationEn;
        public string Hint;
        public string HintEn;
        public string Tag;
        public string TagEn;
        public string Difficulty;
        public string StarterCode;
        public string HiddenTestbench;
    }

    internal sealed class Lesson
    {
        public string Id;
        public string Number;
        public string Track;
        public string TrackEn;
        public string Title;
        public string TitleEn;
        public string Subtitle;
        public string SubtitleEn;
        public string BookRef;
        public string BookRefEn;
        public string Body;
        public string BodyEn;
        public string[] Takeaways;
        public string[] TakeawaysEn;
        public int Minutes;
        public List<Exercise> Exercises;

        public Lesson()
        {
            Exercises = new List<Exercise>();
        }
    }

    [DataContract]
    internal sealed class AppProgress
    {
        [DataMember] public List<string> Completed;
        [DataMember] public int Attempts;
        [DataMember] public int Correct;
        [DataMember] public int XP;
        [DataMember] public string LastStudyDate;
        [DataMember] public int Streak;
        [DataMember] public string Language;

        public AppProgress()
        {
            Completed = new List<string>();
            LastStudyDate = "";
            Streak = 0;
            Language = "zh";
        }
    }

    internal static class I18n
    {
        private static readonly Dictionary<string, string> Zh = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> En = new Dictionary<string, string>();

        static I18n()
        {
            Add("app_title", "SV Sprint - SystemVerilog 学习实验室", "SV Sprint - SystemVerilog Learning Lab");
            Add("tagline", "SystemVerilog 学习实验室", "SystemVerilog Learning Lab");
            Add("fast_track", "10 DAY FAST TRACK", "10 DAY FAST TRACK");
            Add("roadmap", "能力路径", "LEARNING PATH");
            Add("overall", "总进度", "Overall progress");
            Add("progress_hint", "先完成前 6 章即可独立写基础 RTL", "Finish modules 1–6 for basic RTL");
            Add("reset_progress", "重置本地进度", "Reset local progress");
            Add("learn_tab", "知识卡", "LESSON");
            Add("practice_tab", "练习题", "PRACTICE");
            Add("code_tab", "代码实验", "CODE LAB");
            Add("core_knowledge", "核心知识", "CORE CONCEPTS");
            Add("chapter_notes", "本章速记", "KEY TAKEAWAYS");
            Add("learning_loop", "学习闭环", "LEARNING LOOP");
            Add("loop_text", "01  读知识卡\r\n      ↓\r\n02  做两道快题\r\n      ↓\r\n03  跑通代码测试", "01  Read the lesson\r\n      ↓\r\n02  Answer quick checks\r\n      ↓\r\n03  Pass the code tests");
            Add("start_practice", "开始本章练习  →", "Start practice  →");
            Add("instant_feedback", "即时反馈", "INSTANT FEEDBACK");
            Add("answer_first", "先完成题目", "Answer the question");
            Add("feedback_placeholder", "提交后，这里会解释为什么答案正确或错误。", "Submit to see why the answer is correct or incorrect.");
            Add("hint", "提示", "Hint");
            Add("next", "下一题  →", "Next  →");
            Add("submit_answer", "提交答案", "Submit");
            Add("reset", "重置", "Reset");
            Add("run", "▶ 运行", "▶ Run");
            Add("judge", "提交判题", "Run tests");
            Add("judge_again", "再次判题", "Run again");
            Add("run_code", "运行代码", "Run code");
            Add("shortcut", "F5 运行   ·   Ctrl+Enter 提交", "F5 Run   ·   Ctrl+Enter Submit");
            Add("simulation_output", "SIMULATION OUTPUT", "SIMULATION OUTPUT");
            Add("output_tab", "输出", "OUTPUT");
            Add("wave_tab", "波形", "WAVEFORM");
            Add("waiting", "等待运行", "Ready");
            Add("compiling", "正在编译…", "Compiling…");
            Add("compile_failed", "编译失败", "Compile failed");
            Add("run_failed", "运行失败", "Run failed");
            Add("run_timeout", "运行超时", "Timed out");
            Add("run_done", "运行完成  ✓", "Run complete  ✓");
            Add("tests_passed", "全部测试通过  ✓", "All tests passed  ✓");
            Add("tests_failed", "测试未通过", "Tests failed");
            Add("choice", "选择题", "Multiple choice");
            Add("fill", "填空题", "Fill in the blank");
            Add("enter_answer", "在下面输入答案", "Enter your answer below");
            Add("completed_review", "已完成 · 可复习", "Completed · Review anytime");
            Add("review_note", "你已经做对过这道题。再次提交不会重复增加 XP，但很适合用来巩固记忆。", "You already solved this question. Re-submitting will not add XP, but it is useful for review.");
            Add("no_answer", "还没有答案", "No answer yet");
            Add("choose_first", "先选择一个选项或填写答案，再提交。", "Choose an option or enter an answer before submitting.");
            Add("correct", "正确", "Correct");
            Add("try_again", "再想一步", "Try once more");
            Add("reference", "参考路线：", "Book path: ");
            Add("original_note", "（内容为学习平台原创提炼）", " (original learning summary)");
            Add("free_playground", "自由 Playground", "Free Playground");
            Add("back_challenge", "返回题目", "Back to challenge");
            Add("free_title", "自由 SystemVerilog Playground", "Free SystemVerilog Playground");
            Add("free_prompt", "编辑完整设计与 testbench；生成 VCD 后可在右侧查看波形。", "Edit a complete design and testbench. Generated VCD files appear in the waveform tab.");
            Add("wave_empty", "暂无波形\r\n\r\n代码中加入：\r\n$dumpfile(\"wave.vcd\");\r\n$dumpvars(0, top);", "No waveform yet\r\n\r\nAdd this to your testbench:\r\n$dumpfile(\"wave.vcd\");\r\n$dumpvars(0, top);");
            Add("wave_ready", "波形已生成", "Waveform ready");
            Add("sim_ready", "Icarus 12 · 已就绪", "Icarus 12 · Ready");
            Add("sim_missing", "仿真器未连接", "Simulator missing");
            Add("reset_confirm", "确定要清除所有本地学习进度和 XP 吗？代码不会被删除。", "Clear all local progress and XP? Your code will not be deleted.");
            Add("reset_title", "重置进度", "Reset progress");
        }

        private static void Add(string key, string zh, string en)
        {
            Zh[key] = zh;
            En[key] = en;
        }

        public static string Get(string key, bool english)
        {
            Dictionary<string, string> table = english ? En : Zh;
            return table.ContainsKey(key) ? table[key] : key;
        }
    }

    internal static class ResourceLoader
    {
        public static string LastError = "";

        public static string ResourceRoot
        {
            get
            {
                string bundled = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources");
                if (Directory.Exists(bundled)) return bundled;
                string dev = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "desktop", "resources"));
                return dev;
            }
        }

        public static bool Apply(List<Lesson> lessons)
        {
            try
            {
                ApplyLessons(lessons, Path.Combine(ResourceRoot, "lessons.tsv"));
                List<Exercise> exercises = LoadQuestions(Path.Combine(ResourceRoot, "questions.tsv"));
                exercises.AddRange(LoadCodeTasks(Path.Combine(ResourceRoot, "code_tasks.tsv")));
                if (exercises.Count < 20) throw new InvalidDataException("The external question bank is incomplete.");
                foreach (Lesson lesson in lessons) lesson.Exercises.Clear();
                foreach (Exercise ex in exercises)
                {
                    string lessonId = ex.Id.Split('-')[0];
                    Lesson target = lessons.FirstOrDefault(delegate(Lesson l) { return l.Id == lessonId; });
                    if (target != null) target.Exercises.Add(ex);
                }
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return false;
            }
        }

        private static void ApplyLessons(List<Lesson> lessons, string path)
        {
            if (!File.Exists(path)) return;
            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (String.IsNullOrWhiteSpace(raw) || raw.StartsWith("#") || raw.StartsWith("id\t")) continue;
                string[] c = raw.Split('\t');
                if (c.Length < 18) continue;
                Lesson l = lessons.FirstOrDefault(delegate(Lesson item) { return item.Id == c[0]; });
                if (l == null) continue;
                l.Track = U(c[1]); l.TrackEn = U(c[2]);
                l.Title = U(c[3]); l.TitleEn = U(c[4]);
                l.Subtitle = U(c[5]); l.SubtitleEn = U(c[6]);
                l.Body = U(c[7]); l.BodyEn = U(c[8]);
                l.Takeaways = new string[] { U(c[9]), U(c[11]), U(c[13]) };
                l.TakeawaysEn = new string[] { U(c[10]), U(c[12]), U(c[14]) };
                l.BookRef = U(c[15]); l.BookRefEn = U(c[16]);
                int minutes; if (Int32.TryParse(c[17], out minutes)) l.Minutes = minutes;
            }
        }

        private static List<Exercise> LoadQuestions(string path)
        {
            List<Exercise> result = new List<Exercise>();
            if (!File.Exists(path)) return result;
            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (String.IsNullOrWhiteSpace(raw) || raw.StartsWith("#") || raw.StartsWith("id\t")) continue;
                string[] c = raw.Split('\t');
                if (c.Length < 17) continue;
                Exercise ex = new Exercise();
                ex.Id = c[1] + "-" + c[0];
                ex.Kind = c[2] == "fill" ? ExerciseKind.Fill : ExerciseKind.Choice;
                ex.Difficulty = U(c[3]); ex.Tag = U(c[4]); ex.TagEn = U(c[5]);
                ex.Title = U(c[6]); ex.TitleEn = U(c[7]); ex.Prompt = U(c[8]); ex.PromptEn = U(c[9]);
                if (ex.Kind == ExerciseKind.Choice)
                {
                    ex.Options = U(c[10]).Split(new string[] { "~~~" }, StringSplitOptions.None);
                    ex.OptionsEn = U(c[11]).Split(new string[] { "~~~" }, StringSplitOptions.None);
                    Int32.TryParse(c[12], out ex.CorrectIndex);
                }
                else
                {
                    ex.Answers = U(c[12]).Split(new string[] { "~~~" }, StringSplitOptions.RemoveEmptyEntries);
                }
                ex.Explanation = U(c[13]); ex.ExplanationEn = U(c[14]);
                ex.Hint = U(c[15]); ex.HintEn = U(c[16]);
                result.Add(ex);
            }
            return result;
        }

        private static List<Exercise> LoadCodeTasks(string path)
        {
            List<Exercise> result = new List<Exercise>();
            if (!File.Exists(path)) return result;
            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (String.IsNullOrWhiteSpace(raw) || raw.StartsWith("#") || raw.StartsWith("id\t")) continue;
                string[] c = raw.Split('\t');
                if (c.Length < 10) continue;
                string folder = Path.Combine(ResourceRoot, "code", c[9]);
                Exercise ex = new Exercise();
                ex.Id = c[1] + "-" + c[0]; ex.Kind = ExerciseKind.Code; ex.Difficulty = c[2];
                ex.Title = U(c[3]); ex.TitleEn = U(c[4]); ex.Prompt = U(c[5]); ex.PromptEn = U(c[6]);
                ex.Hint = U(c[7]); ex.HintEn = U(c[8]);
                ex.Explanation = "代码会与隐藏测试平台一起编译；全部测试通过后记录进度。";
                ex.ExplanationEn = "Your code is compiled with a hidden testbench. Progress is recorded when all tests pass.";
                ex.StarterCode = File.ReadAllText(Path.Combine(folder, "starter.sv"), Encoding.UTF8);
                ex.HiddenTestbench = File.ReadAllText(Path.Combine(folder, "testbench.sv"), Encoding.UTF8);
                result.Add(ex);
            }
            return result;
        }

        private static string U(string value)
        {
            return (value ?? "").Replace("\\n", "\r\n").Replace("\\t", "\t");
        }
    }

    internal static class ProgressStore
    {
        private static string FolderPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SVSprint"); }
        }

        private static string FilePath
        {
            get { return Path.Combine(FolderPath, "progress-v2.json"); }
        }

        public static AppProgress Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new AppProgress();
                using (FileStream stream = File.OpenRead(FilePath))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(AppProgress));
                    AppProgress value = serializer.ReadObject(stream) as AppProgress;
                    if (value == null) return new AppProgress();
                    if (value.Completed == null) value.Completed = new List<string>();
                    return value;
                }
            }
            catch
            {
                return new AppProgress();
            }
        }

        public static void Save(AppProgress progress)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                using (FileStream stream = File.Create(FilePath))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(AppProgress));
                    serializer.WriteObject(stream, progress);
                }
            }
            catch
            {
                // Progress persistence must never interrupt a study session.
            }
        }

        public static void Reset()
        {
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
            }
            catch { }
        }
    }

    internal static class Palette
    {
        public static readonly Color Canvas = Color.FromArgb(10, 13, 20);
        public static readonly Color Sidebar = Color.FromArgb(14, 18, 28);
        public static readonly Color Surface = Color.FromArgb(20, 25, 38);
        public static readonly Color Surface2 = Color.FromArgb(26, 32, 48);
        public static readonly Color Border = Color.FromArgb(45, 54, 77);
        public static readonly Color Text = Color.FromArgb(238, 242, 255);
        public static readonly Color Muted = Color.FromArgb(143, 153, 177);
        public static readonly Color Cyan = Color.FromArgb(73, 224, 196);
        public static readonly Color CyanDark = Color.FromArgb(31, 150, 133);
        public static readonly Color Purple = Color.FromArgb(142, 116, 255);
        public static readonly Color Orange = Color.FromArgb(255, 178, 96);
        public static readonly Color Red = Color.FromArgb(255, 105, 128);
        public static readonly Color GreenSurface = Color.FromArgb(20, 58, 55);
        public static readonly Color RedSurface = Color.FromArgb(64, 30, 40);
    }

    internal sealed class CardPanel : Panel
    {
        private int radius = 16;

        public int Radius
        {
            get { return radius; }
            set { radius = value; UpdateRegion(); Invalidate(); }
        }

        public CardPanel()
        {
            DoubleBuffered = true;
            BackColor = Palette.Surface;
            Padding = new Padding(1);
            Resize += delegate { UpdateRegion(); };
        }

        private void UpdateRegion()
        {
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, Width, Height), radius))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            using (Pen pen = new Pen(Palette.Border))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
            base.OnPaint(e);
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = Math.Max(2, radius * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal class AccentButton : Button
    {
        private Color normalColor;
        private Color hoverColor;

        public AccentButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.FromArgb(8, 18, 20);
            BackColor = Palette.Cyan;
            normalColor = BackColor;
            hoverColor = Color.FromArgb(100, 239, 214);
            Font = new Font("Segoe UI Semibold", 9.5f);
            Cursor = Cursors.Hand;
            Height = 40;
            Padding = new Padding(12, 0, 12, 0);
            Resize += delegate { UpdateRegion(); };
            MouseEnter += delegate { BackColor = hoverColor; };
            MouseLeave += delegate { BackColor = normalColor; };
        }

        public void SetColors(Color normal, Color hover, Color foreground)
        {
            normalColor = normal;
            hoverColor = hover;
            ForeColor = foreground;
            BackColor = normal;
        }

        private void UpdateRegion()
        {
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = CardPanel.RoundedRect(new Rectangle(0, 0, Width, Height), 9))
            {
                Region = new Region(path);
            }
        }
    }

    internal sealed class ThinProgress : Control
    {
        private int value;

        public int Value
        {
            get { return value; }
            set { this.value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public ThinProgress()
        {
            DoubleBuffered = true;
            Height = 8;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath trackPath = CardPanel.RoundedRect(track, Height / 2))
            using (SolidBrush trackBrush = new SolidBrush(Palette.Surface2))
                e.Graphics.FillPath(trackBrush, trackPath);

            int filled = (int)((Width - 1) * (value / 100.0));
            if (filled > 2)
            {
                Rectangle fill = new Rectangle(0, 0, filled, Height - 1);
                using (GraphicsPath fillPath = CardPanel.RoundedRect(fill, Height / 2))
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(fill, Palette.Cyan, Palette.Purple, 0f))
                    e.Graphics.FillPath(fillBrush, fillPath);
            }
        }
    }

    internal sealed class CodeEditorControl : UserControl
    {
        private readonly Panel linePanel;
        private readonly Timer colorTimer;
        private bool highlighting;

        public RichTextBox Editor { get; private set; }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private const int WM_SETREDRAW = 11;

        public CodeEditorControl()
        {
            BackColor = Color.FromArgb(11, 15, 24);
            linePanel = new Panel();
            linePanel.Dock = DockStyle.Left;
            linePanel.Width = 46;
            linePanel.BackColor = Color.FromArgb(14, 18, 28);
            linePanel.Paint += PaintLineNumbers;

            Editor = new RichTextBox();
            Editor.Dock = DockStyle.Fill;
            Editor.BorderStyle = BorderStyle.None;
            Editor.BackColor = Color.FromArgb(11, 15, 24);
            Editor.ForeColor = Color.FromArgb(207, 216, 242);
            Editor.Font = new Font("Consolas", 11f);
            Editor.WordWrap = false;
            Editor.AcceptsTab = true;
            Editor.DetectUrls = false;
            Editor.ScrollBars = RichTextBoxScrollBars.Both;
            Editor.Padding = new Padding(8);
            Editor.VScroll += delegate { linePanel.Invalidate(); };
            Editor.Resize += delegate { linePanel.Invalidate(); };
            Editor.TextChanged += delegate
            {
                linePanel.Invalidate();
                if (!highlighting)
                {
                    colorTimer.Stop();
                    colorTimer.Start();
                }
            };

            colorTimer = new Timer();
            colorTimer.Interval = 280;
            colorTimer.Tick += delegate
            {
                colorTimer.Stop();
                HighlightNow();
            };

            Controls.Add(Editor);
            Controls.Add(linePanel);
        }

        public string Code
        {
            get { return Editor.Text; }
            set { Editor.Text = value ?? ""; HighlightNow(); }
        }

        private void PaintLineNumbers(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(linePanel.BackColor);
            if (Editor.TextLength == 0) return;
            int firstChar = Editor.GetCharIndexFromPosition(new Point(0, 0));
            int firstLine = Editor.GetLineFromCharIndex(firstChar);
            int lineHeight = TextRenderer.MeasureText("0", Editor.Font).Height;
            int visible = Math.Max(1, Editor.ClientSize.Height / Math.Max(1, lineHeight) + 2);
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(92, 104, 132)))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Far;
                for (int line = firstLine; line < Math.Min(Editor.Lines.Length, firstLine + visible); line++)
                {
                    int charIndex = Editor.GetFirstCharIndexFromLine(line);
                    if (charIndex < 0) continue;
                    Point pos = Editor.GetPositionFromCharIndex(charIndex);
                    e.Graphics.DrawString((line + 1).ToString(), new Font("Consolas", 9f), brush,
                        new RectangleF(0, pos.Y + 2, linePanel.Width - 9, lineHeight), format);
                }
            }
        }

        public void HighlightNow()
        {
            if (!IsHandleCreated || highlighting) return;
            highlighting = true;
            int start = Editor.SelectionStart;
            int length = Editor.SelectionLength;
            SendMessage(Editor.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            try
            {
                Editor.SelectAll();
                Editor.SelectionColor = Color.FromArgb(207, 216, 242);

                ApplyColor(@"\b(module|endmodule|interface|endinterface|package|endpackage|class|endclass|function|endfunction|task|endtask|begin|end|initial|always|always_comb|always_ff|always_latch|assign|logic|bit|wire|reg|int|integer|byte|shortint|longint|string|struct|union|enum|typedef|parameter|localparam|input|output|inout|if|else|case|endcase|for|foreach|while|repeat|return|automatic|static|virtual|extends|constraint|rand|randc|assert|property|endproperty|sequence|endsequence|covergroup|endgroup|posedge|negedge|or)\b", Palette.Purple, RegexOptions.None);
                ApplyColor(@"\$[A-Za-z_][A-Za-z0-9_]*", Palette.Cyan, RegexOptions.None);
                ApplyColor(@"\b\d+'[bBdDhHoO][0-9a-fA-FxXzZ_]+|\b\d+\b", Palette.Orange, RegexOptions.None);
                ApplyColor(@"""(?:\\.|[^""\\])*""", Color.FromArgb(176, 226, 146), RegexOptions.None);
                ApplyColor(@"//.*?$", Color.FromArgb(100, 115, 139), RegexOptions.Multiline);
            }
            catch (ArgumentException)
            {
                // Syntax highlighting is cosmetic. A malformed rule must never interrupt typing.
            }
            finally
            {
                Editor.Select(Math.Min(start, Editor.TextLength), Math.Min(length, Math.Max(0, Editor.TextLength - start)));
                SendMessage(Editor.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                Editor.Invalidate();
                highlighting = false;
            }
        }

        private void ApplyColor(string pattern, Color color, RegexOptions options)
        {
            foreach (Match match in Regex.Matches(Editor.Text, pattern, options, TimeSpan.FromMilliseconds(120)))
            {
                Editor.Select(match.Index, match.Length);
                Editor.SelectionColor = color;
            }
        }
    }

    internal sealed class ProcessResult
    {
        public int ExitCode;
        public string StdOut;
        public string StdErr;
        public bool TimedOut;
    }

    internal sealed class SimulationResult
    {
        public bool ToolAvailable;
        public bool CompileSucceeded;
        public bool RunSucceeded;
        public bool TimedOut;
        public string Output;
        public string VcdText;
        public string VcdFileName;
    }

    internal sealed class WavePoint
    {
        public long Time;
        public string Value;
    }

    internal sealed class WaveSignal
    {
        public string Id;
        public string Name;
        public int Width;
        public List<WavePoint> Points = new List<WavePoint>();
    }

    internal sealed class WaveModel
    {
        public string Timescale = "";
        public long MaxTime;
        public List<WaveSignal> Signals = new List<WaveSignal>();

        public static WaveModel Parse(string text)
        {
            WaveModel model = new WaveModel();
            Dictionary<string, WaveSignal> byId = new Dictionary<string, WaveSignal>();
            Stack<string> scopes = new Stack<string>();
            long currentTime = 0;
            string[] lines = (text ?? "").Replace("\r", "").Split('\n');
            bool inTimescale = false;
            StringBuilder timescale = new StringBuilder();

            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.StartsWith("$timescale"))
                {
                    inTimescale = true;
                    string rest = line.Substring(10).Replace("$end", "").Trim();
                    if (rest.Length > 0) timescale.Append(rest);
                    if (line.Contains("$end")) { inTimescale = false; model.Timescale = timescale.ToString(); }
                    continue;
                }
                if (inTimescale)
                {
                    if (line.StartsWith("$end")) { inTimescale = false; model.Timescale = timescale.ToString().Trim(); }
                    else timescale.Append(line);
                    continue;
                }
                if (line.StartsWith("$scope"))
                {
                    string[] p = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 3) scopes.Push(p[2]);
                    continue;
                }
                if (line.StartsWith("$upscope"))
                {
                    if (scopes.Count > 0) scopes.Pop();
                    continue;
                }
                if (line.StartsWith("$var"))
                {
                    string[] p = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 6 && model.Signals.Count < 64)
                    {
                        int width; if (!Int32.TryParse(p[2], out width)) width = 1;
                        string id = p[3];
                        string reference = String.Join(" ", p.Skip(4).Take(p.Length - 5).ToArray());
                        string[] scopeArray = scopes.Reverse().ToArray();
                        string fullName = (scopeArray.Length > 0 ? String.Join(".", scopeArray) + "." : "") + reference;
                        WaveSignal signal = new WaveSignal();
                        signal.Id = id; signal.Name = fullName; signal.Width = width;
                        model.Signals.Add(signal);
                        if (!byId.ContainsKey(id)) byId[id] = signal;
                    }
                    continue;
                }
                if (line[0] == '#')
                {
                    Int64.TryParse(line.Substring(1), out currentTime);
                    model.MaxTime = Math.Max(model.MaxTime, currentTime);
                    continue;
                }
                if (line[0] == 'b' || line[0] == 'B' || line[0] == 'r' || line[0] == 'R')
                {
                    string[] p = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 2) AddPoint(byId, p[1], currentTime, p[0].Substring(1));
                    continue;
                }
                if ("01xXzZ".IndexOf(line[0]) >= 0 && line.Length > 1)
                    AddPoint(byId, line.Substring(1), currentTime, Char.ToLowerInvariant(line[0]).ToString());
            }
            return model;
        }

        private static void AddPoint(Dictionary<string, WaveSignal> byId, string id, long time, string value)
        {
            WaveSignal signal;
            if (!byId.TryGetValue(id, out signal)) return;
            if (signal.Points.Count > 0 && signal.Points[signal.Points.Count - 1].Value == value) return;
            WavePoint point = new WavePoint(); point.Time = time; point.Value = value; signal.Points.Add(point);
        }
    }

    internal sealed class WaveformViewerControl : ScrollableControl
    {
        private WaveModel model;
        private string emptyText;

        public WaveformViewerControl()
        {
            DoubleBuffered = true;
            AutoScroll = true;
            BackColor = Color.FromArgb(11, 15, 24);
            ForeColor = Palette.Text;
            emptyText = "No waveform";
        }

        public int SignalCount { get { return model == null ? 0 : model.Signals.Count; } }

        public void SetEmptyText(string text)
        {
            emptyText = text;
            if (model == null) Invalidate();
        }

        public bool LoadVcd(string text)
        {
            try
            {
                model = WaveModel.Parse(text);
                AutoScrollMinSize = new Size(880, Math.Max(300, 54 + model.Signals.Count * 42));
                Invalidate();
                return model.Signals.Count > 0;
            }
            catch
            {
                model = null;
                Invalidate();
                return false;
            }
        }

        public void ClearWave()
        {
            model = null;
            AutoScrollMinSize = Size.Empty;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.Clear(BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
            if (model == null || model.Signals.Count == 0)
            {
                using (SolidBrush muted = new SolidBrush(Palette.Muted))
                    e.Graphics.DrawString(emptyText, new Font("Consolas", 9f), muted, new RectangleF(20, 24, Math.Max(260, ClientSize.Width - 40), 180));
                return;
            }

            int labelWidth = 190;
            int waveLeft = labelWidth + 18;
            int waveWidth = Math.Max(620, AutoScrollMinSize.Width - waveLeft - 30);
            long maxTime = Math.Max(1, model.MaxTime);
            using (SolidBrush titleBrush = new SolidBrush(Palette.Cyan))
                e.Graphics.DrawString((String.IsNullOrEmpty(model.Timescale) ? "VCD" : model.Timescale) + "   ·   " + model.Signals.Count + " signals", new Font("Segoe UI Semibold", 8.5f), titleBrush, 12, 10);

            using (Pen grid = new Pen(Color.FromArgb(37, 45, 63)))
            using (SolidBrush timeBrush = new SolidBrush(Color.FromArgb(104, 118, 148)))
            {
                for (int i = 0; i <= 10; i++)
                {
                    int x = waveLeft + i * waveWidth / 10;
                    e.Graphics.DrawLine(grid, x, 35, x, 48 + model.Signals.Count * 42);
                    long t = maxTime * i / 10;
                    e.Graphics.DrawString(t.ToString(), new Font("Consolas", 7.5f), timeBrush, x - 8, 20);
                }
            }

            int row = 0;
            foreach (WaveSignal signal in model.Signals)
            {
                int y = 48 + row * 42;
                DrawSignal(e.Graphics, signal, y, waveLeft, waveWidth, maxTime);
                row++;
            }
        }

        private static void DrawSignal(Graphics g, WaveSignal signal, int y, int left, int width, long maxTime)
        {
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(190, 204, 232)))
            using (StringFormat format = new StringFormat())
            {
                format.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString(signal.Name, new Font("Consolas", 8.2f), nameBrush, new RectangleF(10, y + 8, 176, 22), format);
            }
            using (Pen separator = new Pen(Color.FromArgb(30, 37, 53))) g.DrawLine(separator, 0, y + 38, left + width, y + 38);
            if (signal.Points.Count == 0) return;

            if (signal.Width == 1)
            {
                using (Pen wave = new Pen(Palette.Cyan, 2f))
                {
                    for (int i = 0; i < signal.Points.Count; i++)
                    {
                        WavePoint p = signal.Points[i];
                        long endTime = i + 1 < signal.Points.Count ? signal.Points[i + 1].Time : maxTime;
                        int x1 = left + (int)(p.Time * width / maxTime);
                        int x2 = left + (int)(endTime * width / maxTime);
                        int valueY = p.Value == "1" ? y + 6 : (p.Value == "0" ? y + 30 : y + 18);
                        g.DrawLine(wave, x1, valueY, x2, valueY);
                        if (i + 1 < signal.Points.Count)
                        {
                            string next = signal.Points[i + 1].Value;
                            int nextY = next == "1" ? y + 6 : (next == "0" ? y + 30 : y + 18);
                            g.DrawLine(wave, x2, valueY, x2, nextY);
                        }
                    }
                }
            }
            else
            {
                using (Pen bus = new Pen(Palette.Purple, 1.8f))
                using (SolidBrush valueBrush = new SolidBrush(Color.FromArgb(206, 194, 255)))
                {
                    for (int i = 0; i < signal.Points.Count; i++)
                    {
                        WavePoint p = signal.Points[i];
                        long endTime = i + 1 < signal.Points.Count ? signal.Points[i + 1].Time : maxTime;
                        int x1 = left + (int)(p.Time * width / maxTime);
                        int x2 = left + (int)(endTime * width / maxTime);
                        g.DrawLine(bus, x1 + 4, y + 9, x2 - 4, y + 9);
                        g.DrawLine(bus, x1 + 4, y + 29, x2 - 4, y + 29);
                        g.DrawLine(bus, x1, y + 19, x1 + 4, y + 9);
                        g.DrawLine(bus, x1, y + 19, x1 + 4, y + 29);
                        string value = p.Value.Length > 12 ? p.Value.Substring(0, 12) + "…" : p.Value;
                        if (x2 - x1 > 36) g.DrawString(value, new Font("Consolas", 7.5f), valueBrush, x1 + 8, y + 11);
                    }
                }
            }
        }
    }

    internal static class Simulator
    {
        public static string ToolPath
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string bundled = Path.Combine(baseDir, "tools", "iverilog", "bin", "iverilog.exe");
                if (File.Exists(bundled)) return bundled;

                string devLocal = Path.GetFullPath(Path.Combine(baseDir, "..", "vendor", "iverilog", "bin", "iverilog.exe"));
                if (File.Exists(devLocal)) return devLocal;

                string dev = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "vendor", "iverilog", "bin", "iverilog.exe"));
                if (File.Exists(dev)) return dev;

                string path = Environment.GetEnvironmentVariable("PATH") ?? "";
                foreach (string entry in path.Split(Path.PathSeparator))
                {
                    try
                    {
                        string candidate = Path.Combine(entry.Trim(), "iverilog.exe");
                        if (File.Exists(candidate)) return candidate;
                    }
                    catch { }
                }
                return "";
            }
        }

        public static Task<SimulationResult> RunAsync(string source, bool english)
        {
            return Task.Run(delegate { return Run(source, english); });
        }

        private static SimulationResult Run(string source, bool english)
        {
            SimulationResult result = new SimulationResult();
            string compiler = ToolPath;
            result.ToolAvailable = !String.IsNullOrEmpty(compiler);
            if (!result.ToolAvailable)
            {
                result.Output = english
                    ? "Icarus Verilog was not found. Keep the tools folder beside SVSprint.exe."
                    : "未找到 Icarus Verilog。请保留 tools 文件夹与 SVSprint.exe 在同一目录。";
                return result;
            }

            string work = Path.Combine(Path.GetTempPath(), "SVSprint", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            try
            {
                string sourcePath = Path.Combine(work, "main.sv");
                string outputPath = Path.Combine(work, "sim.vvp");
                File.WriteAllText(sourcePath, source, new UTF8Encoding(false));

                string binDir = Path.GetDirectoryName(compiler);
                string vvp = Path.Combine(binDir, "vvp.exe");
                ProcessResult compile = RunProcess(compiler, "-g2012 -Wall -o \"" + outputPath + "\" \"" + sourcePath + "\"", work, 10000, binDir);
                if (compile.TimedOut)
                {
                    result.TimedOut = true;
                    result.Output = (english ? "Compilation timed out (10 seconds)." : "编译超时（10 秒）。") + "\r\n" + compile.StdOut + compile.StdErr;
                    return result;
                }

                result.CompileSucceeded = compile.ExitCode == 0 && File.Exists(outputPath);
                if (!result.CompileSucceeded)
                {
                    result.Output = (english ? "Compilation failed" : "编译失败") + "\r\n\r\n" + CleanCompilerOutput(compile.StdOut + compile.StdErr, sourcePath);
                    return result;
                }

                if (!File.Exists(vvp))
                {
                    result.Output = english ? "Compilation succeeded, but the vvp.exe runtime is missing." : "编译成功，但缺少 vvp.exe 运行时。";
                    return result;
                }

                ProcessResult run = RunProcess(vvp, "\"" + outputPath + "\"", work, 5000, binDir);
                result.TimedOut = run.TimedOut;
                result.RunSucceeded = !run.TimedOut && run.ExitCode == 0;
                if (run.TimedOut)
                    result.Output = (english
                        ? "Simulation timed out (5 seconds). Check for an endless always/forever loop."
                        : "运行超时（5 秒）。请检查是否存在无法结束的 always/forever 循环。") + "\r\n\r\n" + run.StdOut + run.StdErr;
                else
                    result.Output = (run.StdOut + run.StdErr).Trim();
                if (String.IsNullOrWhiteSpace(result.Output) && result.RunSucceeded)
                    result.Output = english ? "Run complete (the program produced no console output)." : "运行完成（程序没有产生输出）。";
                string[] vcdFiles = Directory.GetFiles(work, "*.vcd", SearchOption.AllDirectories);
                if (vcdFiles.Length > 0)
                {
                    FileInfo selected = vcdFiles.Select(delegate(string f) { return new FileInfo(f); }).OrderByDescending(delegate(FileInfo f) { return f.LastWriteTimeUtc; }).First();
                    if (selected.Length <= 12 * 1024 * 1024)
                    {
                        result.VcdText = File.ReadAllText(selected.FullName, Encoding.ASCII);
                        result.VcdFileName = selected.Name;
                    }
                    else
                    {
                        result.Output += "\r\n\r\n[VCD too large to display: " + selected.Length + " bytes]";
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Output = (english ? "Simulator error: " : "运行器异常：") + ex.Message;
                return result;
            }
            finally
            {
                try { Directory.Delete(work, true); } catch { }
            }
        }

        private static ProcessResult RunProcess(string fileName, string arguments, string workingDirectory, int timeoutMs, string binDir)
        {
            ProcessStartInfo start = new ProcessStartInfo();
            start.FileName = fileName;
            start.Arguments = arguments;
            start.WorkingDirectory = workingDirectory;
            start.UseShellExecute = false;
            start.CreateNoWindow = true;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.StandardOutputEncoding = Encoding.UTF8;
            start.StandardErrorEncoding = Encoding.UTF8;
            start.EnvironmentVariables["PATH"] = binDir + Path.PathSeparator + (start.EnvironmentVariables["PATH"] ?? "");

            using (Process process = new Process())
            {
                process.StartInfo = start;
                process.Start();
                Task<string> stdout = process.StandardOutput.ReadToEndAsync();
                Task<string> stderr = process.StandardError.ReadToEndAsync();
                bool exited = process.WaitForExit(timeoutMs);
                if (!exited)
                {
                    try { process.Kill(); } catch { }
                    process.WaitForExit();
                }
                Task.WaitAll(new Task[] { stdout, stderr }, 2000);
                ProcessResult result = new ProcessResult();
                result.TimedOut = !exited;
                result.ExitCode = exited ? process.ExitCode : -1;
                result.StdOut = stdout.IsCompleted ? stdout.Result : "";
                result.StdErr = stderr.IsCompleted ? stderr.Result : "";
                return result;
            }
        }

        private static string CleanCompilerOutput(string text, string sourcePath)
        {
            return (text ?? "").Replace(sourcePath, "main.sv").Replace(sourcePath.Replace("\\", "/"), "main.sv").Trim();
        }
    }

    internal static class LessonBank
    {
        public static List<Lesson> Build()
        {
            List<Lesson> lessons = new List<Lesson>();

            Lesson l1 = NewLesson("l1", "01", "基础心智", "并发与仿真时间", "先像硬件一样思考，再开始写语法", "教材第 1、16、23 章", 22,
                "SystemVerilog 描述的是同时工作的硬件与测试平台。多个 initial/always 块彼此并发，每个块内部的语句才按顺序执行。\r\n\r\n时间由事件控制推进：#5 表示等待 5 个时间单位，@(posedge clk) 表示等待时钟上升沿。理解“并发块 + 时间事件”是看懂仿真的第一把钥匙。\r\n\r\n快速规则：组合逻辑先想输入到输出的当前关系；时序逻辑再想哪个时钟边沿更新状态；测试平台负责产生激励、观察结果和结束仿真。",
                new string[] { "initial/always 块并发", "块内语句顺序执行", "事件控制推动仿真时间" });
            l1.Exercises.Add(Choice("l1-c1", "谁先运行？", "同一 module 中有两个 initial 块。仿真开始时，它们的关系是什么？",
                new string[] { "按源码先后完整执行", "在时间 0 并发启动", "只有第一个会执行", "综合器随机选择一个" }, 1,
                "initial 块在仿真开始时并发启动；每个块内部仍按语句顺序执行。", "把每个 initial 想成一条独立线程。"));
            l1.Exercises.Add(Fill("l1-f1", "等待边沿", "填写事件控制：等待 clk 的上升沿应写成 @（________）。",
                new string[] { "posedge clk", "posedge(clk)" }, "posedge clk", "posedge 表示信号由 0 跳变为 1 的采样边沿。"));
            l1.Exercises.Add(Code("l1-code", "把时间变成状态", "补全 initial 块：state 在 0ns 为 0，5ns 变为 1，再过 5ns 变为 2。",
                "module dut(output logic [1:0] state);\r\n  initial begin\r\n    // TODO: 完成三个时刻的赋值\r\n  end\r\nendmodule\r\n",
                "module tb; logic [1:0] state; dut u(state); initial begin #1; if(state!==0) $fatal(1, \"t=1 state should be 0\"); #5; if(state!==1) $fatal(1, \"t=6 state should be 1\"); #5; if(state!==2) $fatal(1, \"t=11 state should be 2\"); $display(\"SVSPRINT_PASS timeline\"); $finish; end endmodule",
                "使用阻塞赋值，并在后两次赋值前分别写 #5。"));
            lessons.Add(l1);

            Lesson l2 = NewLesson("l2", "02", "RTL 基础", "logic 与四态世界", "掌握 0 / 1 / X / Z，以及 net 与 variable", "教材第 2、12 章", 25,
                "硬件不只有 0 和 1。四态类型还包含 X（未知）与 Z（高阻），它们能暴露未初始化、总线冲突和断开连接。logic 是常用变量类型，wire 是常用网络类型。\r\n\r\n判断经验：端口或信号由连续连接驱动时，net 很自然；由过程块赋值时使用 variable。SystemVerilog 的 logic 能替代多数旧式 reg，但它不意味着“自动生成寄存器”。\r\n\r\n运算时优先区分逻辑运算（&&、||）与按位运算（&、|、^）。对向量做归约时，单目 &、|、^ 会把所有位压成 1 位。",
                new string[] { "logic 是四态变量", "wire 表示连接网络", "X/Z 是验证线索，不是噪声" });
            l2.Exercises.Add(Choice("l2-c1", "四态类型", "logic 变量能够表达哪一组状态？",
                new string[] { "仅 0 和 1", "0、1、X、Z", "0 到 255", "true、false、null" }, 1,
                "logic 是四态类型，可以表达 0、1、未知 X 和高阻 Z。", "想想未初始化信号通常显示什么。"));
            l2.Exercises.Add(Fill("l2-f1", "网络类型", "最常用、用于表达连接关系的 net 类型是 ________。",
                new string[] { "wire" }, "wire", "wire 由驱动源的值解析得到，本身不是过程变量。"));
            l2.Exercises.Add(Code("l2-code", "四组输入全通过", "补全组合逻辑，使 y 等于 a 与 b 的按位 AND。",
                "module dut(input logic a, input logic b, output logic y);\r\n  // TODO: 写一条连续赋值\r\nendmodule\r\n",
                "module tb; logic a,b,y; integer i; dut u(a,b,y); initial begin for(i=0;i<4;i=i+1) begin {a,b}=i; #1; if(y !== (a & b)) $fatal(1, \"case %0d failed\", i); end $display(\"SVSPRINT_PASS and_gate\"); $finish; end endmodule",
                "连续赋值的形式是 assign y = ...;"));
            lessons.Add(l2);

            Lesson l3 = NewLesson("l3", "03", "数据建模", "数组、队列与结构", "用正确的数据形状降低验证代码复杂度", "教材第 3、4、5、6 章", 28,
                "packed 维度写在变量名前，形成可参与位运算的连续比特向量；unpacked 维度写在变量名后，形成元素集合。例如 logic [7:0] bytes [4] 是 4 个 8 位元素。\r\n\r\n动态数组适合运行时决定长度，队列适合频繁从两端 push/pop，关联数组适合稀疏索引。struct 把相关字段聚合成一个语义对象，packed struct 还能作为整体位向量传输。\r\n\r\n选择容器先问三件事：长度是否固定？索引是否连续？是否需要从两端增删？",
                new string[] { "packed 在名字前", "unpacked 在名字后", "队列适合先进先出数据流" });
            l3.Exercises.Add(Choice("l3-c1", "维度在哪里", "声明 logic [7:0] mem [16]; 中，哪一部分是 unpacked 维度？",
                new string[] { "[7:0]", "[16]", "logic", "mem" }, 1,
                "变量名后的 [16] 是 unpacked 数组维度；[7:0] 是每个元素的 packed 位宽。", "看维度位于变量名的哪一侧。"));
            l3.Exercises.Add(Fill("l3-f1", "队尾入队", "向队列 q 的尾部加入 item，应调用 q.________(item)。",
                new string[] { "push_back" }, "push_back", "push_back 在队尾插入，pop_front 从队首取出，组合起来就是常见 FIFO。"));
            l3.Exercises.Add(Code("l3-code", "八位奇偶校验", "补全 parity，使它等于 data 八个位的异或归约结果。",
                "module dut(input logic [7:0] data, output logic parity);\r\n  // TODO: 使用归约运算符\r\nendmodule\r\n",
                "module tb; logic [7:0] data; logic parity; integer i; dut u(data,parity); initial begin for(i=0;i<256;i=i+1) begin data=i; #1; if(parity !== ^data) $fatal(1, \"data=%0h failed\", data); end $display(\"SVSPRINT_PASS parity\"); $finish; end endmodule",
                "单目 ^ 是异或归约：^data。"));
            lessons.Add(l3);

            Lesson l4 = NewLesson("l4", "04", "结构化设计", "module、package 与 interface", "把设计边界、共享定义和连接协议分开", "教材第 7、9、11 章", 27,
                "module 是 RTL 的基本层级单元；parameter 让实例可配置，localparam 只允许模块内部使用。端口列表优先使用 ANSI 风格，把方向、类型和名字放在一起。\r\n\r\npackage 用来共享 typedef、parameter、function 与 class；用 import pkg::* 或显式 pkg::name 引用。interface 把一组相关信号和协议操作聚合起来，modport 再限定不同角色看到的方向。\r\n\r\n边界清晰比语法炫技更重要：模块负责实现，package 负责共享类型，interface 负责连接协议。",
                new string[] { "module 表达层级", "package 共享定义", "interface 聚合协议信号" });
            l4.Exercises.Add(Choice("l4-c1", "不可覆盖的参数", "如果一个常量不希望被实例覆盖，应优先声明为？",
                new string[] { "parameter", "localparam", "wire", "genvar" }, 1,
                "localparam 只在定义它的作用域内确定，实例化时不能覆盖。", "名字里已经暗示它是 local。"));
            l4.Exercises.Add(Fill("l4-f1", "导入整个包", "导入包 common_pkg 中所有可见名字：import common_pkg::________;",
                new string[] { "*" }, "*", "通配导入写作 import common_pkg::*; 大型项目中显式引用可减少命名冲突。"));
            l4.Exercises.Add(Code("l4-code", "参数化二选一", "补全 WIDTH 位 mux2：sel=0 选 a，sel=1 选 b。",
                "module mux2 #(parameter WIDTH=4) (\r\n  input  logic [WIDTH-1:0] a, b,\r\n  input  logic sel,\r\n  output logic [WIDTH-1:0] y\r\n);\r\n  // TODO\r\nendmodule\r\n",
                "module tb; logic [7:0] a,b,y; logic sel; mux2 #(.WIDTH(8)) u(a,b,sel,y); initial begin a=8'h35; b=8'hCA; sel=0; #1; if(y!==a) $fatal(1, \"sel0\"); sel=1; #1; if(y!==b) $fatal(1, \"sel1\"); $display(\"SVSPRINT_PASS mux\"); $finish; end endmodule",
                "条件运算符可写成 sel ? b : a。"));
            lessons.Add(l4);

            Lesson l5 = NewLesson("l5", "05", "RTL 核心", "组合逻辑与时序逻辑", "always_comb、always_ff 和锁存器风险", "教材第 16、17、23 章", 32,
                "always_comb 适合组合逻辑：工具自动推导敏感信号，并检查一些常见错误。每条执行路径都要给输出赋值，否则会保留旧值并推导锁存器。\r\n\r\nalways_ff 适合触发器：状态只在指定边沿更新，通常使用非阻塞赋值 <=。一个实用约定是：组合块用阻塞赋值 =，时序块用非阻塞赋值 <=。\r\n\r\n复位策略要与项目一致。异步低有效复位常写作 @(posedge clk or negedge rst_n)，同步复位则只在时钟边沿检查。",
                new string[] { "组合逻辑覆盖所有路径", "时序逻辑使用 <=", "一个状态寄存器只由一个块驱动" });
            l5.Exercises.Add(Choice("l5-c1", "锁存器从哪里来", "always_comb 中哪种情况最容易意外推导锁存器？",
                new string[] { "使用 logic 类型", "某些分支没有给输出赋值", "使用 case 语句", "写了注释" }, 1,
                "组合逻辑若在部分路径不赋值，输出需要保留旧值，于是出现锁存行为。", "组合逻辑的输出必须由当前输入完全决定。"));
            l5.Exercises.Add(Fill("l5-f1", "专用时序块", "表达边沿触发寄存器的 SystemVerilog 专用过程块是 ________。",
                new string[] { "always_ff" }, "always_ff", "always_ff 明确表达触发器意图，并允许工具做额外检查。"));
            l5.Exercises.Add(Code("l5-code", "带异步复位的 D 触发器", "补全 dff：rst_n=0 时 q 清零，否则在 clk 上升沿采样 d。",
                "module dff(input logic clk, input logic rst_n, input logic d, output logic q);\r\n  // TODO: 使用 always_ff 和非阻塞赋值\r\nendmodule\r\n",
                "module tb; logic clk=0,rst_n=1,d=0,q; dff u(clk,rst_n,d,q); always #5 clk=~clk; initial begin #1; rst_n=0; #1; if(q!==0) $fatal(1, \"reset failed\"); rst_n=1; d=1; @(posedge clk); #1; if(q!==1) $fatal(1, \"capture 1 failed\"); d=0; @(posedge clk); #1; if(q!==0) $fatal(1, \"capture 0 failed\"); $display(\"SVSPRINT_PASS dff\"); $finish; end endmodule",
                "敏感列表使用 posedge clk or negedge rst_n；块内先判断 if(!rst_n)。"));
            lessons.Add(l5);

            Lesson l6 = NewLesson("l6", "06", "可复用代码", "task、function 与赋值语义", "封装行为，并避开阻塞/非阻塞竞态", "教材第 22、23 章", 25,
                "function 适合立即返回计算结果，不能消耗仿真时间；task 可以包含时间控制并返回多个 output/inout。参数方向要明确，纯计算函数优先 automatic，避免重入时共享局部状态。\r\n\r\n阻塞赋值 = 会立即更新左值，适合组合计算的逐步求值。非阻塞赋值 <= 把更新安排到当前时间片稍后执行，适合多个寄存器在同一时钟沿同时采样旧值。\r\n\r\n把重复计算放进 function，把包含握手或等待的测试平台流程放进 task。",
                new string[] { "function 不推进时间", "task 可以等待事件", "时序状态使用非阻塞赋值" });
            l6.Exercises.Add(Choice("l6-c1", "谁能等待时钟", "哪一种子程序可以合法包含 @(posedge clk)？",
                new string[] { "function", "task", "localparam", "typedef" }, 1,
                "task 可以消耗仿真时间；function 必须在调用所在时间点完成。", "选择更像“过程”的那个构造。"));
            l6.Exercises.Add(Fill("l6-f1", "非阻塞运算符", "时序逻辑中常用的非阻塞赋值运算符是 ________。",
                new string[] { "<=" }, "<=", "<= 让一组寄存器在同一边沿基于旧值计算，再统一更新。"));
            l6.Exercises.Add(Code("l6-code", "封装 popcount", "补全 automatic function，返回 8 位 value 中 1 的数量。",
                "module dut(input logic [7:0] data, output logic [3:0] count);\r\n  function automatic [3:0] popcount(input logic [7:0] value);\r\n    integer i;\r\n    begin\r\n      // TODO: 初始化 popcount，并循环累加\r\n    end\r\n  endfunction\r\n  assign count = popcount(data);\r\nendmodule\r\n",
                "module tb; logic [7:0] data; logic [3:0] count; integer i,j,expected; dut u(data,count); initial begin for(i=0;i<256;i=i+1) begin data=i; expected=0; for(j=0;j<8;j=j+1) expected=expected+data[j]; #1; if(count!==expected) $fatal(1, \"data=%0h expected=%0d got=%0d\",data,expected,count); end $display(\"SVSPRINT_PASS popcount\"); $finish; end endmodule",
                "先 popcount = 0；再 for(i=0; i<8; i=i+1) popcount = popcount + value[i];"));
            lessons.Add(l6);

            Lesson l7 = NewLesson("l7", "07", "验证抽象", "类与面向对象测试平台", "handle、继承、多态与深浅拷贝", "教材第 8 章", 30,
                "class 用动态对象组织事务、驱动器、监视器和记分板。变量保存的是对象 handle；把一个 handle 赋给另一个变量，并不会复制对象本身。需要独立副本时要实现明确的 copy/clone 策略。\r\n\r\nextends 建立继承，virtual method 让基类 handle 调用派生类行为，多态由此产生。构造函数 new 负责建立有效对象状态。\r\n\r\n学习重点不是背 OOP 术语，而是能看懂典型验证结构：transaction 描述数据，driver 驱动 DUT，monitor 采样，scoreboard 比较。",
                new string[] { "class 变量保存 handle", "virtual 方法支持多态", "验证组件各司其职" });
            l7.Exercises.Add(Choice("l7-c1", "handle 赋值", "执行 b = a;（a、b 均为同类 handle）后，通常发生什么？",
                new string[] { "自动深拷贝对象", "两个 handle 指向同一对象", "对象被释放", "编译错误" }, 1,
                "class 变量是 handle；普通赋值复制 handle，因此两个变量引用同一对象。", "类比两个快捷方式指向同一个文件。"));
            l7.Exercises.Add(Fill("l7-f1", "动态派发", "希望基类方法可由派生类覆盖并动态派发，应在方法前使用关键字 ________。",
                new string[] { "virtual" }, "virtual", "virtual 方法根据运行时对象类型选择实现，是多态的基础。"));
            lessons.Add(l7);

            Lesson l8 = NewLesson("l8", "08", "随机验证", "约束随机与可复现性", "rand、constraint、randomize 与 seed", "教材第 13 章", 31,
                "约束随机不是“随便随机”。rand/randc 标记可随机字段，constraint 描述合法空间，randomize() 求解出满足约束的值。目标是用较少手写用例探索更多状态。\r\n\r\n随机必须可复现：失败时记录 seed 和关键事务。约束也要保持可解，过度约束会隐藏场景，冲突约束会让 randomize() 返回失败。\r\n\r\n功能覆盖回答“哪些场景走过了”，断言回答“行为是否正确”，二者与约束随机形成闭环。",
                new string[] { "约束定义合法空间", "randomize 返回成功/失败", "记录 seed 才能重现问题" });
            l8.Exercises.Add(Choice("l8-c1", "随机化失败", "obj.randomize() 返回 0 最可能表示什么？",
                new string[] { "随机到了数值 0", "约束求解失败", "仿真自动结束", "覆盖率达到 100%" }, 1,
                "randomize() 的返回值表示求解是否成功；0 表示没有找到满足全部活动约束的解。", "返回值是状态，不是随机结果。"));
            l8.Exercises.Add(Fill("l8-f1", "声明随机字段", "把 class 字段声明为可随机化变量，需要在类型前使用关键字 ________。",
                new string[] { "rand" }, "rand", "rand 每次可产生任意合法值；randc 倾向在重复前遍历取值。"));
            lessons.Add(l8);

            Lesson l9 = NewLesson("l9", "09", "可执行规格", "SystemVerilog Assertions", "从立即断言到时序属性", "教材第 14 章", 34,
                "立即断言在过程执行到该语句时立刻检查表达式，适合局部条件。并发断言在时钟上采样信号，并用 sequence/property 描述跨周期关系。\r\n\r\n|-> 是重叠蕴含，后件从同一采样周期开始；|=> 是非重叠蕴含，后件从下一周期开始。disable iff 常用于复位期间关闭属性。\r\n\r\n写断言时先用自然语言明确：在哪个时钟采样？触发条件是什么？结果要在第几个周期满足？复位如何处理？",
                new string[] { "立即断言检查当前点", "并发断言描述跨周期关系", "明确时钟与复位" });
            l9.Exercises.Add(Choice("l9-c1", "下一周期检查", "若 req 为真后，ack 必须从下一拍开始满足，通常使用哪种蕴含？",
                new string[] { "|->", "|=>", "&&", "inside" }, 1,
                "非重叠蕴含 |=> 的后件从下一采样周期开始；|-> 从当前周期开始。", "关键字是“下一拍”。"));
            l9.Exercises.Add(Fill("l9-f1", "复位期间关闭属性", "并发属性常用 ________ iff (!rst_n) 在复位期间终止检查。",
                new string[] { "disable" }, "disable", "disable iff 是异步关闭条件，常用于让复位期间的属性尝试失效。"));
            lessons.Add(l9);

            Lesson l10 = NewLesson("l10", "10", "验证闭环", "覆盖率、同步与调试", "covergroup、mailbox、semaphore 与波形", "教材第 15、18、19、24、25 章", 29,
                "功能覆盖用 covergroup、coverpoint、bins 和 cross 衡量已探索的输入与场景空间。覆盖率高不代表设计一定正确，它只说明你定义的目标被采样到了。\r\n\r\nmailbox 在并发组件间传递事务，semaphore 控制有限资源访问，clocking block 统一测试平台的采样与驱动时序。调试时同时看日志、断言与波形，先定位第一个错误时刻。\r\n\r\n完成闭环：产生激励 → 驱动 DUT → 监视事务 → 记分板比较 → 断言定位 → 覆盖率衡量缺口。",
                new string[] { "覆盖率衡量场景", "mailbox 传递事务", "先找第一个错误时刻" });
            l10.Exercises.Add(Choice("l10-c1", "100% 覆盖意味着什么", "功能覆盖率达到 100% 能直接证明什么？",
                new string[] { "设计绝对没有 bug", "已命中所定义的覆盖目标", "所有断言都成立", "代码可以综合" }, 1,
                "100% 只说明定义出的覆盖模型已全部命中；遗漏的目标和功能错误仍可能存在。", "覆盖率只会回答你提出的问题。"));
            l10.Exercises.Add(Fill("l10-f1", "组件间传事务", "SystemVerilog 中常用于生产者与消费者之间传递事务的同步容器是 ________。",
                new string[] { "mailbox" }, "mailbox", "mailbox 提供 put/get/peek 等操作，适合并发验证组件间传递对象。"));
            lessons.Add(l10);

            return lessons;
        }

        private static Lesson NewLesson(string id, string number, string track, string title, string subtitle, string bookRef, int minutes, string body, string[] takeaways)
        {
            Lesson lesson = new Lesson();
            lesson.Id = id;
            lesson.Number = number;
            lesson.Track = track;
            lesson.Title = title;
            lesson.Subtitle = subtitle;
            lesson.BookRef = bookRef;
            lesson.Minutes = minutes;
            lesson.Body = body;
            lesson.Takeaways = takeaways;
            return lesson;
        }

        private static Exercise Choice(string id, string title, string prompt, string[] options, int correct, string explanation, string hint)
        {
            Exercise ex = new Exercise();
            ex.Id = id;
            ex.Kind = ExerciseKind.Choice;
            ex.Title = title;
            ex.Prompt = prompt;
            ex.Options = options;
            ex.CorrectIndex = correct;
            ex.Explanation = explanation;
            ex.Hint = hint;
            return ex;
        }

        private static Exercise Fill(string id, string title, string prompt, string[] answers, string explanation, string hint)
        {
            Exercise ex = new Exercise();
            ex.Id = id;
            ex.Kind = ExerciseKind.Fill;
            ex.Title = title;
            ex.Prompt = prompt;
            ex.Answers = answers;
            ex.Explanation = explanation;
            ex.Hint = hint;
            return ex;
        }

        private static Exercise Code(string id, string title, string prompt, string starter, string hidden, string hint)
        {
            Exercise ex = new Exercise();
            ex.Id = id;
            ex.Kind = ExerciseKind.Code;
            ex.Title = title;
            ex.Prompt = prompt;
            ex.StarterCode = starter;
            ex.HiddenTestbench = hidden;
            ex.Hint = hint;
            ex.Explanation = "代码会与隐藏测试平台一起编译；全部测试通过后记录进度。";
            return ex;
        }
    }

    internal sealed class MainForm : Form
    {
        private readonly List<Lesson> lessons;
        private AppProgress progress;
        private int lessonIndex;
        private int practiceIndex;
        private Exercise currentPractice;
        private Exercise currentCode;
        private string mode;
        private bool isEnglish;
        private bool playgroundMode;

        private Panel header;
        private Panel sidebar;
        private Panel workspace;
        private FlowLayoutPanel lessonList;
        private readonly List<Button> lessonButtons;
        private Label xpLabel;
        private Label streakLabel;
        private Label simText;
        private AccentButton languageButton;
        private Label progressText;
        private ThinProgress overallProgress;
        private Label moduleEyebrow;
        private Label moduleTitle;
        private Label moduleSubtitle;
        private Button learnTab;
        private Button practiceTab;
        private Button codeTab;
        private Panel contentHost;
        private Panel learnView;
        private Panel practiceView;
        private Panel codeView;

        private RichTextBox lessonBody;
        private Label bookReference;
        private Label takeaway1;
        private Label takeaway2;
        private Label takeaway3;

        private Label exerciseCounter;
        private Label exerciseType;
        private Label exerciseTitle;
        private Label exercisePrompt;
        private FlowLayoutPanel answerArea;
        private TextBox fillAnswer;
        private Label feedbackTitle;
        private Label feedbackBody;
        private CardPanel feedbackCard;
        private AccentButton submitAnswerButton;
        private AccentButton nextAnswerButton;
        private AccentButton hintButton;

        private Label codeTitle;
        private Label codePrompt;
        private Label codeStatus;
        private CodeEditorControl editor;
        private RichTextBox console;
        private AccentButton runButton;
        private AccentButton submitCodeButton;
        private AccentButton resetCodeButton;
        private AccentButton playgroundButton;
        private AccentButton outputTabButton;
        private AccentButton waveTabButton;
        private WaveformViewerControl waveform;

        public MainForm()
        {
            lessons = LessonBank.Build();
            ResourceLoader.Apply(lessons);
            progress = ProgressStore.Load();
            isEnglish = String.Equals(progress.Language, "en", StringComparison.OrdinalIgnoreCase);
            lessonButtons = new List<Button>();
            lessonIndex = 0;
            practiceIndex = 0;
            mode = "learn";
            playgroundMode = false;

            Text = "SV Sprint - SystemVerilog 学习实验室";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1120, 720);
            Size = new Size(1280, 800);
            BackColor = Palette.Canvas;
            ForeColor = Palette.Text;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            KeyDown += HandleShortcuts;

            TouchStudyDate();
            BuildShell();
            LoadLesson(0);
            SetMode("learn");
            ApplyLanguage();
            Shown += delegate { AdjustSplitters(); };
            Resize += delegate { AdjustSplitters(); };
        }

        private void TouchStudyDate()
        {
            DateTime today = DateTime.Today;
            DateTime last;
            if (!DateTime.TryParse(progress.LastStudyDate, out last))
            {
                progress.Streak = 1;
            }
            else if (last.Date == today)
            {
                // Keep the current streak.
            }
            else if (last.Date == today.AddDays(-1))
            {
                progress.Streak = Math.Max(1, progress.Streak + 1);
            }
            else
            {
                progress.Streak = 1;
            }
            progress.LastStudyDate = today.ToString("yyyy-MM-dd");
            ProgressStore.Save(progress);
        }

        private void BuildShell()
        {
            workspace = new Panel();
            workspace.Dock = DockStyle.Fill;
            workspace.BackColor = Palette.Canvas;

            sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 286;
            sidebar.BackColor = Palette.Sidebar;
            sidebar.Padding = new Padding(18, 18, 14, 18);

            header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 72;
            header.BackColor = Palette.Sidebar;
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Palette.Border))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            Controls.Add(workspace);
            Controls.Add(sidebar);
            Controls.Add(header);

            BuildHeader();
            BuildSidebar();
            BuildWorkspace();
        }

        private void BuildHeader()
        {
            Panel logoMark = new Panel();
            logoMark.Size = new Size(38, 38);
            logoMark.Location = new Point(22, 17);
            logoMark.BackColor = Palette.Cyan;
            logoMark.Paint += delegate(object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen dark = new Pen(Palette.Canvas, 3f))
                {
                    e.Graphics.DrawLine(dark, 10, 11, 22, 11);
                    e.Graphics.DrawLine(dark, 22, 11, 15, 26);
                    e.Graphics.DrawLine(dark, 15, 26, 28, 26);
                }
            };
            logoMark.Resize += delegate
            {
                using (GraphicsPath p = CardPanel.RoundedRect(new Rectangle(0, 0, logoMark.Width, logoMark.Height), 10))
                    logoMark.Region = new Region(p);
            };

            Label logo = MakeLabel("SV SPRINT", 15f, Palette.Text, true);
            logo.Location = new Point(72, 15);
            logo.AutoSize = true;
            Label tagline = MakeLabel("SystemVerilog 学习实验室", 8.5f, Palette.Muted, false);
            Localize(tagline, "tagline");
            tagline.Location = new Point(73, 42);
            tagline.AutoSize = true;

            Panel headerStats = new Panel();
            headerStats.Dock = DockStyle.Right;
            headerStats.Width = 590;
            headerStats.BackColor = Palette.Sidebar;

            Panel simPill = new Panel();
            simPill.Size = new Size(174, 34);
            simPill.Location = new Point(18, 19);
            simPill.BackColor = Palette.Surface2;
            simPill.Resize += delegate
            {
                using (GraphicsPath p = CardPanel.RoundedRect(new Rectangle(0, 0, simPill.Width, simPill.Height), 17))
                    simPill.Region = new Region(p);
            };
            Label simDot = MakeLabel("●", 9f, String.IsNullOrEmpty(Simulator.ToolPath) ? Palette.Red : Palette.Cyan, true);
            simDot.AutoSize = true;
            simDot.Location = new Point(13, 7);
            simText = MakeLabel(String.IsNullOrEmpty(Simulator.ToolPath) ? "仿真器未连接" : "Icarus 12 · 已就绪", 8.8f, Palette.Text, true);
            simText.AutoSize = true;
            simText.Location = new Point(34, 8);
            simPill.Controls.Add(simDot);
            simPill.Controls.Add(simText);

            streakLabel = MakeLabel("🔥 1 天连续", 9f, Palette.Orange, true);
            streakLabel.AutoSize = true;
            streakLabel.Location = new Point(210, 27);

            xpLabel = MakeLabel("0 XP", 10f, Palette.Cyan, true);
            xpLabel.AutoSize = true;
            xpLabel.Location = new Point(380, 25);

            languageButton = new AccentButton();
            languageButton.Size = new Size(92, 34);
            languageButton.Location = new Point(478, 19);
            languageButton.Text = isEnglish ? "中文" : "ENGLISH";
            languageButton.SetColors(Palette.Surface2, Color.FromArgb(43, 52, 75), Palette.Cyan);
            languageButton.Click += ToggleLanguage;

            header.Controls.Add(logoMark);
            header.Controls.Add(logo);
            header.Controls.Add(tagline);
            headerStats.Controls.Add(simPill);
            headerStats.Controls.Add(streakLabel);
            headerStats.Controls.Add(xpLabel);
            headerStats.Controls.Add(languageButton);
            header.Controls.Add(headerStats);
        }

        private void BuildSidebar()
        {
            Label pathLabel = MakeLabel("10 DAY FAST TRACK", 8f, Palette.Cyan, true);
            Localize(pathLabel, "fast_track");
            pathLabel.Dock = DockStyle.Top;
            pathLabel.Height = 22;

            Label pathTitle = MakeLabel("能力路径", 16f, Palette.Text, true);
            Localize(pathTitle, "roadmap");
            pathTitle.Dock = DockStyle.Top;
            pathTitle.Height = 35;

            CardPanel progressCard = new CardPanel();
            progressCard.Dock = DockStyle.Top;
            progressCard.Height = 96;
            progressCard.Margin = new Padding(0, 6, 0, 12);
            progressCard.Padding = new Padding(15, 13, 15, 12);
            progressCard.BackColor = Palette.Surface;
            Label pTitle = MakeLabel("总进度", 9f, Palette.Muted, false);
            Localize(pTitle, "overall");
            pTitle.Location = new Point(15, 12);
            pTitle.AutoSize = true;
            progressText = MakeLabel("0 / 26", 9f, Palette.Text, true);
            progressText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            progressText.AutoSize = false;
            progressText.AutoEllipsis = false;
            progressText.Size = new Size(115, 22);
            progressText.TextAlign = ContentAlignment.MiddleRight;
            progressText.Location = new Point(120, 8);
            overallProgress = new ThinProgress();
            overallProgress.Location = new Point(15, 42);
            overallProgress.Size = new Size(220, 8);
            overallProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label pHint = MakeLabel("先完成前 6 章即可独立写 RTL", 8.2f, Palette.Muted, false);
            Localize(pHint, "progress_hint");
            pHint.AutoSize = true;
            pHint.Location = new Point(15, 63);
            progressCard.Controls.Add(pTitle);
            progressCard.Controls.Add(progressText);
            progressCard.Controls.Add(overallProgress);
            progressCard.Controls.Add(pHint);

            lessonList = new FlowLayoutPanel();
            lessonList.Dock = DockStyle.Fill;
            lessonList.FlowDirection = FlowDirection.TopDown;
            lessonList.WrapContents = false;
            lessonList.AutoScroll = true;
            lessonList.BackColor = Palette.Sidebar;
            lessonList.Padding = new Padding(0, 8, 0, 8);

            for (int i = 0; i < lessons.Count; i++)
            {
                int captured = i;
                Button button = new Button();
                button.Size = new Size(224, 55);
                button.Margin = new Padding(0, 0, 0, 5);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(12, 0, 8, 0);
                button.Font = new Font("Segoe UI Semibold", 9.5f);
                button.ForeColor = Palette.Muted;
                button.BackColor = Palette.Sidebar;
                button.Cursor = Cursors.Hand;
                button.Text = lessons[i].Number + "   " + lessons[i].Title;
                button.Click += delegate { playgroundMode = false; LoadLesson(captured); };
                button.Resize += delegate
                {
                    using (GraphicsPath p = CardPanel.RoundedRect(new Rectangle(0, 0, button.Width, button.Height), 10))
                        button.Region = new Region(p);
                };
                lessonButtons.Add(button);
                lessonList.Controls.Add(button);
            }

            AccentButton resetProgress = new AccentButton();
            resetProgress.Dock = DockStyle.Bottom;
            resetProgress.Height = 36;
            resetProgress.Text = "重置本地进度";
            Localize(resetProgress, "reset_progress");
            resetProgress.SetColors(Palette.Surface2, Color.FromArgb(38, 45, 64), Palette.Muted);
            resetProgress.Click += ResetProgress;

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 172;
            top.Controls.Add(progressCard);
            top.Controls.Add(pathTitle);
            top.Controls.Add(pathLabel);

            sidebar.Controls.Add(lessonList);
            sidebar.Controls.Add(resetProgress);
            sidebar.Controls.Add(top);
        }

        private void BuildWorkspace()
        {
            Panel moduleHeader = new Panel();
            moduleHeader.Dock = DockStyle.Top;
            moduleHeader.Height = 148;
            moduleHeader.Padding = new Padding(28, 18, 28, 0);

            moduleEyebrow = MakeLabel("01 · 基础心智 · 22 MIN", 8.2f, Palette.Cyan, true);
            moduleEyebrow.Location = new Point(28, 18);
            moduleEyebrow.AutoSize = true;
            moduleTitle = MakeLabel("并发与仿真时间", 20f, Palette.Text, true);
            moduleTitle.Location = new Point(26, 41);
            moduleTitle.AutoSize = true;
            moduleSubtitle = MakeLabel("先像硬件一样思考，再开始写语法", 9.5f, Palette.Muted, false);
            moduleSubtitle.Location = new Point(29, 89);
            moduleSubtitle.AutoSize = true;

            learnTab = MakeTab("知识卡", "learn");
            practiceTab = MakeTab("练习题", "practice");
            codeTab = MakeTab("代码实验", "code");
            learnTab.Location = new Point(29, 119);
            practiceTab.Location = new Point(123, 119);
            codeTab.Location = new Point(217, 119);

            moduleHeader.Controls.Add(moduleEyebrow);
            moduleHeader.Controls.Add(moduleTitle);
            moduleHeader.Controls.Add(moduleSubtitle);
            moduleHeader.Controls.Add(learnTab);
            moduleHeader.Controls.Add(practiceTab);
            moduleHeader.Controls.Add(codeTab);

            contentHost = new Panel();
            contentHost.Dock = DockStyle.Fill;
            contentHost.Padding = new Padding(26, 14, 26, 24);
            contentHost.BackColor = Palette.Canvas;

            BuildLearnView();
            BuildPracticeView();
            BuildCodeView();
            contentHost.Controls.Add(learnView);
            contentHost.Controls.Add(practiceView);
            contentHost.Controls.Add(codeView);

            workspace.Controls.Add(contentHost);
            workspace.Controls.Add(moduleHeader);
        }

        private Button MakeTab(string text, string tabMode)
        {
            Button button = new Button();
            button.Text = text;
            Localize(button, tabMode + "_tab");
            button.Size = new Size(86, 28);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Palette.Canvas;
            button.ForeColor = Palette.Muted;
            button.Font = new Font("Segoe UI Semibold", 9f);
            button.Cursor = Cursors.Hand;
            button.Click += delegate { SetMode(tabMode); };
            return button;
        }

        private void BuildLearnView()
        {
            learnView = new Panel();
            learnView.Dock = DockStyle.Fill;
            learnView.BackColor = Palette.Canvas;

            CardPanel lessonCard = new CardPanel();
            lessonCard.Dock = DockStyle.Fill;
            lessonCard.Padding = new Padding(26, 24, 26, 22);
            lessonCard.BackColor = Palette.Surface;

            Label lessonLabel = MakeLabel("核心知识", 8.2f, Palette.Cyan, true);
            Localize(lessonLabel, "core_knowledge");
            lessonLabel.Dock = DockStyle.Top;
            lessonLabel.Height = 24;
            lessonBody = new RichTextBox();
            lessonBody.Dock = DockStyle.Fill;
            lessonBody.BackColor = Palette.Surface;
            lessonBody.ForeColor = Color.FromArgb(210, 218, 239);
            lessonBody.Font = new Font("Segoe UI", 10.5f);
            lessonBody.BorderStyle = BorderStyle.None;
            lessonBody.ReadOnly = true;
            lessonBody.ScrollBars = RichTextBoxScrollBars.Vertical;
            lessonBody.DetectUrls = false;
            lessonBody.TabStop = false;
            bookReference = MakeLabel("教材第 1、16、23 章", 8.5f, Palette.Muted, false);
            bookReference.Dock = DockStyle.Bottom;
            bookReference.Height = 25;
            lessonCard.Controls.Add(lessonBody);
            lessonCard.Controls.Add(bookReference);
            lessonCard.Controls.Add(lessonLabel);

            Panel gap = new Panel();
            gap.Dock = DockStyle.Right;
            gap.Width = 16;
            gap.BackColor = Palette.Canvas;

            CardPanel sideCard = new CardPanel();
            sideCard.Dock = DockStyle.Right;
            sideCard.Width = 326;
            sideCard.Padding = new Padding(22);
            sideCard.BackColor = Palette.Surface;
            Label speedLabel = MakeLabel("本章速记", 13f, Palette.Text, true);
            Localize(speedLabel, "chapter_notes");
            speedLabel.Dock = DockStyle.Top;
            speedLabel.Height = 40;
            takeaway1 = MakeTakeawayLabel();
            takeaway2 = MakeTakeawayLabel();
            takeaway3 = MakeTakeawayLabel();
            takeaway3.Dock = DockStyle.Top;
            takeaway2.Dock = DockStyle.Top;
            takeaway1.Dock = DockStyle.Top;

            CardPanel loopCard = new CardPanel();
            loopCard.Dock = DockStyle.Bottom;
            loopCard.Height = 158;
            loopCard.Padding = new Padding(16);
            loopCard.BackColor = Palette.Surface2;
            Label loopTitle = MakeLabel("学习闭环", 9.5f, Palette.Text, true);
            Localize(loopTitle, "learning_loop");
            loopTitle.Dock = DockStyle.Top;
            loopTitle.Height = 28;
            Label loopText = MakeLabel("01  读知识卡\r\n      ↓\r\n02  做两道快题\r\n      ↓\r\n03  跑通代码测试", 9f, Palette.Muted, false);
            Localize(loopText, "loop_text");
            loopText.Dock = DockStyle.Fill;
            loopCard.Controls.Add(loopText);
            loopCard.Controls.Add(loopTitle);

            AccentButton startPractice = new AccentButton();
            startPractice.Dock = DockStyle.Bottom;
            startPractice.Height = 43;
            startPractice.Text = "开始本章练习  →";
            Localize(startPractice, "start_practice");
            startPractice.Click += delegate { SetMode("practice"); };

            sideCard.Controls.Add(loopCard);
            sideCard.Controls.Add(startPractice);
            sideCard.Controls.Add(takeaway3);
            sideCard.Controls.Add(takeaway2);
            sideCard.Controls.Add(takeaway1);
            sideCard.Controls.Add(speedLabel);

            lessonCard.Dock = DockStyle.None;
            gap.Dock = DockStyle.None;
            sideCard.Dock = DockStyle.None;
            learnView.Controls.Add(lessonCard);
            learnView.Controls.Add(gap);
            learnView.Controls.Add(sideCard);
            EventHandler learnLayout = delegate
            {
                int sideWidth = Math.Max(286, Math.Min(330, learnView.ClientSize.Width / 3));
                int mainWidth = Math.Max(280, learnView.ClientSize.Width - sideWidth - 16);
                lessonCard.SetBounds(0, 0, mainWidth, learnView.ClientSize.Height);
                gap.SetBounds(mainWidth, 0, 16, learnView.ClientSize.Height);
                sideCard.SetBounds(mainWidth + 16, 0, sideWidth, learnView.ClientSize.Height);
            };
            learnView.Resize += learnLayout;
            learnLayout(learnView, EventArgs.Empty);
        }

        private Label MakeTakeawayLabel()
        {
            Label label = MakeLabel("✓  要点", 9.2f, Color.FromArgb(205, 216, 240), true);
            label.Height = 44;
            label.Padding = new Padding(0, 8, 0, 6);
            return label;
        }

        private void BuildPracticeView()
        {
            practiceView = new Panel();
            practiceView.Dock = DockStyle.Fill;
            practiceView.BackColor = Palette.Canvas;

            CardPanel questionCard = new CardPanel();
            questionCard.Dock = DockStyle.Fill;
            questionCard.Padding = new Padding(28, 24, 28, 22);
            questionCard.BackColor = Palette.Surface;

            Panel questionTop = new Panel();
            questionTop.Dock = DockStyle.Top;
            questionTop.Height = 30;
            exerciseType = MakeLabel("选择题", 8.2f, Palette.Cyan, true);
            exerciseType.AutoSize = true;
            exerciseType.Location = new Point(0, 3);
            exerciseCounter = MakeLabel("1 / 2", 8.5f, Palette.Muted, true);
            exerciseCounter.AutoSize = true;
            exerciseCounter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exerciseCounter.Location = new Point(500, 3);
            questionTop.Controls.Add(exerciseType);
            questionTop.Controls.Add(exerciseCounter);

            exerciseTitle = MakeLabel("谁先运行？", 16f, Palette.Text, true);
            exerciseTitle.Dock = DockStyle.Top;
            exerciseTitle.Height = 46;
            exercisePrompt = MakeLabel("题目", 10.5f, Color.FromArgb(211, 220, 242), false);
            exercisePrompt.Dock = DockStyle.Top;
            exercisePrompt.Height = 66;

            answerArea = new FlowLayoutPanel();
            answerArea.Dock = DockStyle.Fill;
            answerArea.FlowDirection = FlowDirection.TopDown;
            answerArea.WrapContents = false;
            answerArea.AutoScroll = true;
            answerArea.Padding = new Padding(0, 8, 0, 8);
            answerArea.BackColor = Palette.Surface;

            Panel actions = new Panel();
            actions.Dock = DockStyle.Bottom;
            actions.Height = 54;
            hintButton = new AccentButton();
            hintButton.Size = new Size(86, 40);
            hintButton.Location = new Point(0, 7);
            hintButton.Text = "提示";
            Localize(hintButton, "hint");
            hintButton.SetColors(Palette.Surface2, Color.FromArgb(39, 47, 68), Palette.Muted);
            hintButton.Click += ShowHint;
            nextAnswerButton = new AccentButton();
            nextAnswerButton.Size = new Size(96, 40);
            nextAnswerButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nextAnswerButton.Text = "下一题  →";
            Localize(nextAnswerButton, "next");
            nextAnswerButton.SetColors(Palette.Surface2, Color.FromArgb(45, 52, 75), Palette.Text);
            nextAnswerButton.Click += NextPractice;
            submitAnswerButton = new AccentButton();
            submitAnswerButton.Size = new Size(108, 40);
            submitAnswerButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            submitAnswerButton.Text = "提交答案";
            Localize(submitAnswerButton, "submit_answer");
            submitAnswerButton.Click += SubmitAnswer;
            actions.Controls.Add(hintButton);
            actions.Controls.Add(nextAnswerButton);
            actions.Controls.Add(submitAnswerButton);
            actions.Resize += delegate
            {
                submitAnswerButton.Location = new Point(actions.ClientSize.Width - 108, 7);
                nextAnswerButton.Location = new Point(actions.ClientSize.Width - 216, 7);
            };

            questionCard.Controls.Add(answerArea);
            questionCard.Controls.Add(actions);
            questionCard.Controls.Add(exercisePrompt);
            questionCard.Controls.Add(exerciseTitle);
            questionCard.Controls.Add(questionTop);

            Panel gap = new Panel();
            gap.Dock = DockStyle.Right;
            gap.Width = 16;
            gap.BackColor = Palette.Canvas;

            feedbackCard = new CardPanel();
            feedbackCard.Dock = DockStyle.Right;
            feedbackCard.Width = 330;
            feedbackCard.Padding = new Padding(22);
            feedbackCard.BackColor = Palette.Surface;
            Label feedbackLabel = MakeLabel("即时反馈", 8.2f, Palette.Muted, true);
            Localize(feedbackLabel, "instant_feedback");
            feedbackLabel.Dock = DockStyle.Top;
            feedbackLabel.Height = 32;
            feedbackTitle = MakeLabel("先完成题目", 14f, Palette.Text, true);
            Localize(feedbackTitle, "answer_first");
            feedbackTitle.Dock = DockStyle.Top;
            feedbackTitle.Height = 48;
            feedbackBody = MakeLabel("提交后，这里会解释为什么答案正确或错误。", 9.5f, Palette.Muted, false);
            Localize(feedbackBody, "feedback_placeholder");
            feedbackBody.Dock = DockStyle.Fill;
            feedbackBody.Padding = new Padding(0, 4, 0, 0);
            feedbackCard.Controls.Add(feedbackBody);
            feedbackCard.Controls.Add(feedbackTitle);
            feedbackCard.Controls.Add(feedbackLabel);

            questionCard.Dock = DockStyle.None;
            gap.Dock = DockStyle.None;
            feedbackCard.Dock = DockStyle.None;
            practiceView.Controls.Add(questionCard);
            practiceView.Controls.Add(gap);
            practiceView.Controls.Add(feedbackCard);
            EventHandler practiceLayout = delegate
            {
                int sideWidth = Math.Max(286, Math.Min(330, practiceView.ClientSize.Width / 3));
                int mainWidth = Math.Max(280, practiceView.ClientSize.Width - sideWidth - 16);
                questionCard.SetBounds(0, 0, mainWidth, practiceView.ClientSize.Height);
                gap.SetBounds(mainWidth, 0, 16, practiceView.ClientSize.Height);
                feedbackCard.SetBounds(mainWidth + 16, 0, sideWidth, practiceView.ClientSize.Height);
            };
            practiceView.Resize += practiceLayout;
            practiceLayout(practiceView, EventArgs.Empty);
        }

        private void BuildCodeView()
        {
            codeView = new Panel();
            codeView.Dock = DockStyle.Fill;
            codeView.BackColor = Palette.Canvas;

            CardPanel codeCard = new CardPanel();
            codeCard.Dock = DockStyle.Fill;
            codeCard.Padding = new Padding(1);
            codeCard.BackColor = Color.FromArgb(11, 15, 24);

            Panel codeHeader = new Panel();
            codeHeader.Dock = DockStyle.Top;
            codeHeader.Height = 92;
            codeHeader.BackColor = Palette.Surface;
            codeHeader.Padding = new Padding(20, 13, 20, 8);
            codeTitle = MakeLabel("代码实验", 12.5f, Palette.Text, true);
            codeTitle.Dock = DockStyle.Top;
            codeTitle.Height = 28;
            codePrompt = MakeLabel("编写并运行 SystemVerilog", 8.8f, Palette.Muted, false);
            codePrompt.Dock = DockStyle.Fill;
            playgroundButton = new AccentButton();
            playgroundButton.Size = new Size(142, 34);
            playgroundButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            playgroundButton.Text = "自由 Playground";
            Localize(playgroundButton, "free_playground");
            playgroundButton.SetColors(Palette.Surface2, Color.FromArgb(43, 52, 75), Palette.Cyan);
            playgroundButton.Click += TogglePlayground;
            codeHeader.Controls.Add(codePrompt);
            codeHeader.Controls.Add(codeTitle);
            codeHeader.Controls.Add(playgroundButton);
            playgroundButton.BringToFront();
            codeHeader.Resize += delegate { playgroundButton.Location = new Point(codeHeader.ClientSize.Width - 162, 15); };

            Panel codeActions = new Panel();
            codeActions.Dock = DockStyle.Bottom;
            codeActions.Height = 58;
            codeActions.BackColor = Palette.Surface;
            codeActions.Padding = new Padding(18, 9, 18, 9);
            Label shortcut = MakeLabel("F5 运行   ·   Ctrl+Enter 提交", 8.3f, Palette.Muted, false);
            Localize(shortcut, "shortcut");
            shortcut.AutoSize = true;
            shortcut.Location = new Point(18, 20);
            resetCodeButton = new AccentButton();
            resetCodeButton.Size = new Size(88, 38);
            resetCodeButton.Padding = new Padding(8, 0, 8, 0);
            resetCodeButton.Text = "重置";
            Localize(resetCodeButton, "reset");
            resetCodeButton.SetColors(Palette.Surface2, Color.FromArgb(42, 50, 72), Palette.Muted);
            resetCodeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            resetCodeButton.Click += ResetCode;
            runButton = new AccentButton();
            runButton.Size = new Size(104, 38);
            runButton.Text = "▶ 运行";
            Localize(runButton, "run");
            runButton.SetColors(Color.FromArgb(44, 52, 75), Color.FromArgb(57, 66, 93), Palette.Text);
            runButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            runButton.Click += async delegate { await RunCode(false); };
            submitCodeButton = new AccentButton();
            submitCodeButton.Size = new Size(120, 38);
            submitCodeButton.Text = "提交判题";
            Localize(submitCodeButton, "judge");
            submitCodeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            submitCodeButton.Click += async delegate { await RunCode(true); };
            codeActions.Controls.Add(shortcut);
            codeActions.Controls.Add(resetCodeButton);
            codeActions.Controls.Add(runButton);
            codeActions.Controls.Add(submitCodeButton);
            codeActions.Resize += delegate
            {
                submitCodeButton.Location = new Point(codeActions.ClientSize.Width - 138, 10);
                runButton.Location = new Point(codeActions.ClientSize.Width - 252, 10);
                resetCodeButton.Location = new Point(codeActions.ClientSize.Width - 350, 10);
            };

            editor = new CodeEditorControl();
            editor.Dock = DockStyle.Fill;
            editor.Editor.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Tab)
                {
                    int pos = editor.Editor.SelectionStart;
                    editor.Editor.SelectedText = "  ";
                    editor.Editor.SelectionStart = pos + 2;
                    e.SuppressKeyPress = true;
                }
            };
            codeCard.Controls.Add(editor);
            codeCard.Controls.Add(codeActions);
            codeCard.Controls.Add(codeHeader);

            Panel gap = new Panel();
            gap.Dock = DockStyle.Right;
            gap.Width = 16;
            gap.BackColor = Palette.Canvas;

            CardPanel consoleCard = new CardPanel();
            consoleCard.Dock = DockStyle.Right;
            consoleCard.Width = 360;
            consoleCard.Padding = new Padding(18, 16, 18, 16);
            consoleCard.BackColor = Palette.Surface;
            Label consoleLabel = MakeLabel("SIMULATION OUTPUT", 8.2f, Palette.Cyan, true);
            Localize(consoleLabel, "simulation_output");
            consoleLabel.Dock = DockStyle.Top;
            consoleLabel.Height = 28;
            codeStatus = MakeLabel("等待运行", 13f, Palette.Text, true);
            codeStatus.Dock = DockStyle.Top;
            codeStatus.Height = 42;
            console = new RichTextBox();
            console.Dock = DockStyle.Fill;
            console.ReadOnly = true;
            console.BackColor = Color.FromArgb(11, 15, 24);
            console.ForeColor = Color.FromArgb(190, 204, 232);
            console.BorderStyle = BorderStyle.None;
            console.Font = new Font("Consolas", 9.5f);
            console.Text = "> 点击“运行”编译当前代码\r\n> 语言模式：SystemVerilog 2012\r\n> 运行上限：5 秒";
            waveform = new WaveformViewerControl();
            waveform.Dock = DockStyle.Fill;
            waveform.Visible = false;
            waveform.SetEmptyText(I18n.Get("wave_empty", isEnglish));

            Panel resultTabs = new Panel();
            resultTabs.Dock = DockStyle.Top;
            resultTabs.Height = 38;
            resultTabs.BackColor = Palette.Surface;
            outputTabButton = new AccentButton();
            outputTabButton.Size = new Size(98, 30);
            outputTabButton.Padding = new Padding(8, 0, 8, 0);
            outputTabButton.Location = new Point(0, 2);
            outputTabButton.Text = "输出";
            Localize(outputTabButton, "output_tab");
            outputTabButton.Click += delegate { SetResultView(false); };
            waveTabButton = new AccentButton();
            waveTabButton.Size = new Size(108, 30);
            waveTabButton.Padding = new Padding(8, 0, 8, 0);
            waveTabButton.Location = new Point(104, 2);
            waveTabButton.Text = "波形";
            Localize(waveTabButton, "wave_tab");
            waveTabButton.SetColors(Palette.Surface2, Color.FromArgb(43, 52, 75), Palette.Muted);
            waveTabButton.Click += delegate { SetResultView(true); };
            resultTabs.Controls.Add(outputTabButton);
            resultTabs.Controls.Add(waveTabButton);
            consoleCard.Controls.Add(console);
            consoleCard.Controls.Add(waveform);
            consoleCard.Controls.Add(resultTabs);
            consoleCard.Controls.Add(codeStatus);
            consoleCard.Controls.Add(consoleLabel);

            codeCard.Dock = DockStyle.None;
            gap.Dock = DockStyle.None;
            consoleCard.Dock = DockStyle.None;
            codeView.Controls.Add(codeCard);
            codeView.Controls.Add(gap);
            codeView.Controls.Add(consoleCard);
            EventHandler codeLayout = delegate
            {
                int sideWidth = Math.Max(360, Math.Min(440, codeView.ClientSize.Width * 2 / 5));
                int mainWidth = Math.Max(320, codeView.ClientSize.Width - sideWidth - 16);
                codeCard.SetBounds(0, 0, mainWidth, codeView.ClientSize.Height);
                gap.SetBounds(mainWidth, 0, 16, codeView.ClientSize.Height);
                consoleCard.SetBounds(mainWidth + 16, 0, sideWidth, codeView.ClientSize.Height);
            };
            codeView.Resize += codeLayout;
            codeLayout(codeView, EventArgs.Empty);
        }

        private void LoadLesson(int index)
        {
            if (index < 0 || index >= lessons.Count) return;
            lessonIndex = index;
            practiceIndex = 0;
            Lesson lesson = lessons[index];
            moduleEyebrow.Text = lesson.Number + "  ·  " + LessonTrack(lesson).ToUpperInvariant() + "  ·  " + lesson.Minutes + " MIN";
            moduleTitle.Text = LessonTitle(lesson);
            moduleSubtitle.Text = LessonSubtitle(lesson);
            lessonBody.Text = LessonBodyText(lesson);
            bookReference.Text = T("reference") + LessonBook(lesson) + T("original_note");
            string[] takeaways = LessonTakeaways(lesson);
            takeaway1.Text = "✓  " + takeaways[0];
            takeaway2.Text = "✓  " + takeaways[1];
            takeaway3.Text = "✓  " + takeaways[2];

            for (int i = 0; i < lessonButtons.Count; i++)
            {
                bool active = i == lessonIndex;
                lessonButtons[i].BackColor = active ? Palette.Surface2 : Palette.Sidebar;
                lessonButtons[i].ForeColor = active ? Palette.Text : Palette.Muted;
                lessonButtons[i].Text = lessons[i].Number + (active ? "   ●  " : "      ") + LessonTitle(lessons[i]);
            }

            LoadPractice();
            LoadCodeExercise();
            UpdateProgressUi();
        }

        private void SetMode(string newMode)
        {
            mode = newMode;
            learnView.Visible = newMode == "learn";
            practiceView.Visible = newMode == "practice";
            codeView.Visible = newMode == "code";
            if (learnView.Visible) learnView.BringToFront();
            if (practiceView.Visible) practiceView.BringToFront();
            if (codeView.Visible) codeView.BringToFront();
            StyleTab(learnTab, newMode == "learn");
            StyleTab(practiceTab, newMode == "practice");
            StyleTab(codeTab, newMode == "code");
        }

        private void StyleTab(Button button, bool active)
        {
            button.ForeColor = active ? Palette.Cyan : Palette.Muted;
            button.BackColor = active ? Palette.Surface2 : Palette.Canvas;
            button.FlatAppearance.BorderSize = active ? 1 : 0;
            button.FlatAppearance.BorderColor = active ? Palette.Border : Palette.Canvas;
        }

        private void LoadPractice()
        {
            List<Exercise> items = lessons[lessonIndex].Exercises.Where(delegate(Exercise e) { return e.Kind != ExerciseKind.Code; }).ToList();
            if (items.Count == 0) return;
            if (practiceIndex >= items.Count) practiceIndex = 0;
            currentPractice = items[practiceIndex];
            exerciseCounter.Text = (practiceIndex + 1) + " / " + items.Count;
            exerciseType.Text = (currentPractice.Kind == ExerciseKind.Choice ? T("choice") : T("fill")) + " · " + ExerciseTag(currentPractice) + " · " + ExerciseDifficulty(currentPractice) + " · 30 XP";
            exerciseTitle.Text = ExerciseTitleText(currentPractice);
            exercisePrompt.Text = ExercisePromptText(currentPractice);
            feedbackCard.BackColor = Palette.Surface;
            feedbackTitle.Text = progress.Completed.Contains(currentPractice.Id) ? T("completed_review") : T("answer_first");
            feedbackTitle.ForeColor = progress.Completed.Contains(currentPractice.Id) ? Palette.Cyan : Palette.Text;
            feedbackBody.Text = progress.Completed.Contains(currentPractice.Id) ? T("review_note") : T("feedback_placeholder");
            answerArea.Controls.Clear();
            fillAnswer = null;

            if (currentPractice.Kind == ExerciseKind.Choice)
            {
                string[] options = ExerciseOptions(currentPractice);
                for (int i = 0; i < options.Length; i++)
                {
                    RadioButton option = new RadioButton();
                    option.Tag = i;
                    option.Text = ((char)('A' + i)) + "    " + options[i];
                    option.Size = new Size(Math.Max(420, answerArea.ClientSize.Width - 30), 50);
                    option.Margin = new Padding(0, 0, 0, 8);
                    option.Padding = new Padding(14, 0, 8, 0);
                    option.Appearance = Appearance.Button;
                    option.FlatStyle = FlatStyle.Flat;
                    option.FlatAppearance.BorderColor = Palette.Border;
                    option.FlatAppearance.CheckedBackColor = Color.FromArgb(29, 63, 63);
                    option.BackColor = Palette.Surface2;
                    option.ForeColor = Color.FromArgb(209, 218, 240);
                    option.Font = new Font("Segoe UI", 9.5f);
                    option.Cursor = Cursors.Hand;
                    answerArea.Controls.Add(option);
                }
            }
            else
            {
                Label prompt = MakeLabel(T("enter_answer"), 8.5f, Palette.Muted, false);
                prompt.AutoSize = true;
                prompt.Margin = new Padding(0, 0, 0, 8);
                fillAnswer = new TextBox();
                fillAnswer.Size = new Size(Math.Max(420, answerArea.ClientSize.Width - 30), 48);
                fillAnswer.Margin = new Padding(0, 0, 0, 8);
                fillAnswer.BorderStyle = BorderStyle.FixedSingle;
                fillAnswer.BackColor = Color.FromArgb(11, 15, 24);
                fillAnswer.ForeColor = Palette.Text;
                fillAnswer.Font = new Font("Consolas", 12f);
                fillAnswer.KeyDown += delegate(object sender, KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        SubmitAnswer(sender, EventArgs.Empty);
                        e.SuppressKeyPress = true;
                    }
                };
                answerArea.Controls.Add(prompt);
                answerArea.Controls.Add(fillAnswer);
            }
        }

        private void LoadCodeExercise()
        {
            currentCode = lessons[lessonIndex].Exercises.FirstOrDefault(delegate(Exercise e) { return e.Kind == ExerciseKind.Code; });
            if (currentCode == null) playgroundMode = true;
            playgroundButton.Visible = currentCode != null;
            playgroundButton.Text = playgroundMode ? T("back_challenge") : T("free_playground");
            if (playgroundMode)
            {
                codeTitle.Text = T("free_title");
                codePrompt.Text = T("free_prompt");
                editor.Code = PlaygroundSample();
                submitCodeButton.Text = T("run_code");
            }
            else
            {
                codeTitle.Text = ExerciseTitleText(currentCode);
                codePrompt.Text = ExercisePromptText(currentCode);
                editor.Code = currentCode.StarterCode;
                submitCodeButton.Text = progress.Completed.Contains(currentCode.Id) ? T("judge_again") : T("judge");
            }
            codeStatus.Text = T("waiting");
            codeStatus.ForeColor = Palette.Text;
            console.Text = isEnglish
                ? "> Click Run to compile the current code\r\n> Language: SystemVerilog 2012\r\n> Hidden tests: " + ((!playgroundMode && currentCode != null) ? "loaded" : "none")
                : "> 点击“运行”编译当前代码\r\n> 语言模式：SystemVerilog 2012\r\n> 隐藏测试：" + ((!playgroundMode && currentCode != null) ? "已加载" : "无");
            waveform.ClearWave();
            SetResultView(false);
        }

        private static string PlaygroundSample()
        {
            return "`timescale 1ns/1ps\r\n" +
                "module playground;\r\n" +
                "  logic clk = 0;\r\n" +
                "  logic rst_n = 0;\r\n" +
                "  logic [3:0] count = 0;\r\n\r\n" +
                "  always #5 clk = ~clk;\r\n" +
                "  always_ff @(posedge clk or negedge rst_n) begin\r\n" +
                "    if (!rst_n) count <= 0;\r\n" +
                "    else count <= count + 1'b1;\r\n" +
                "  end\r\n\r\n" +
                "  initial begin\r\n" +
                "    $dumpfile(\"wave.vcd\");\r\n" +
                "    $dumpvars(0, playground);\r\n" +
                "    #2 rst_n = 1;\r\n" +
                "    #78;\r\n" +
                "    $display(\"final count = %0d\", count);\r\n" +
                "    $finish;\r\n" +
                "  end\r\n" +
                "endmodule\r\n";
        }

        private void SubmitAnswer(object sender, EventArgs e)
        {
            if (currentPractice == null) return;
            bool correct = false;
            bool hasAnswer = false;
            if (currentPractice.Kind == ExerciseKind.Choice)
            {
                foreach (Control control in answerArea.Controls)
                {
                    RadioButton radio = control as RadioButton;
                    if (radio != null && radio.Checked)
                    {
                        hasAnswer = true;
                        correct = (int)radio.Tag == currentPractice.CorrectIndex;
                    }
                }
            }
            else if (fillAnswer != null)
            {
                string value = fillAnswer.Text.Trim();
                hasAnswer = value.Length > 0;
                correct = currentPractice.Answers.Any(delegate(string a) { return String.Equals(a.Trim(), value, StringComparison.OrdinalIgnoreCase); });
            }

            if (!hasAnswer)
            {
                feedbackCard.BackColor = Palette.RedSurface;
                feedbackTitle.ForeColor = Palette.Orange;
                feedbackTitle.Text = T("no_answer");
                feedbackBody.Text = T("choose_first");
                return;
            }

            progress.Attempts++;
            if (correct)
            {
                progress.Correct++;
                CompleteExercise(currentPractice.Id, 30);
                feedbackCard.BackColor = Palette.GreenSurface;
                feedbackTitle.ForeColor = Palette.Cyan;
                feedbackTitle.Text = T("correct") + "  +30 XP";
                feedbackBody.Text = ExerciseExplanation(currentPractice);
            }
            else
            {
                feedbackCard.BackColor = Palette.RedSurface;
                feedbackTitle.ForeColor = Palette.Red;
                feedbackTitle.Text = T("try_again");
                feedbackBody.Text = ExerciseExplanation(currentPractice);
            }
            ProgressStore.Save(progress);
            UpdateProgressUi();
        }

        private void ShowHint(object sender, EventArgs e)
        {
            if (currentPractice == null) return;
            feedbackCard.BackColor = Color.FromArgb(43, 39, 67);
            feedbackTitle.ForeColor = Color.FromArgb(192, 177, 255);
            feedbackTitle.Text = T("hint");
            feedbackBody.Text = ExerciseHint(currentPractice);
        }

        private void NextPractice(object sender, EventArgs e)
        {
            int count = lessons[lessonIndex].Exercises.Count(delegate(Exercise ex) { return ex.Kind != ExerciseKind.Code; });
            practiceIndex = (practiceIndex + 1) % Math.Max(1, count);
            LoadPractice();
        }

        private async Task RunCode(bool judge)
        {
            if (runButton.Enabled == false) return;
            runButton.Enabled = false;
            submitCodeButton.Enabled = false;
            resetCodeButton.Enabled = false;
            playgroundButton.Enabled = false;
            codeStatus.ForeColor = Palette.Orange;
            codeStatus.Text = T("compiling");
            console.ForeColor = Color.FromArgb(190, 204, 232);
            console.Text = isEnglish ? "> iverilog -g2012 main.sv\r\n> Please wait…" : "> iverilog -g2012 main.sv\r\n> 请稍候…";
            SetResultView(false);

            string source = editor.Code;
            if (judge && currentCode != null && !playgroundMode)
                source += "\r\n\r\n// --- SV Sprint hidden testbench ---\r\n" + currentCode.HiddenTestbench;

            SimulationResult result = await Simulator.RunAsync(source, isEnglish);
            console.Text = String.IsNullOrWhiteSpace(result.Output) ? (isEnglish ? "Run complete." : "运行完成。") : result.Output;
            if (!String.IsNullOrEmpty(result.VcdText))
            {
                bool waveOk = waveform.LoadVcd(result.VcdText);
                if (waveOk)
                {
                    codeStatus.Text = T("wave_ready") + " · " + waveform.SignalCount + " signals";
                    SetResultView(true);
                }
            }
            else waveform.ClearWave();
            if (!result.ToolAvailable || !result.CompileSucceeded || !result.RunSucceeded)
            {
                codeStatus.Text = result.TimedOut ? T("run_timeout") : (result.CompileSucceeded ? T("run_failed") : T("compile_failed"));
                codeStatus.ForeColor = Palette.Red;
                console.ForeColor = Color.FromArgb(255, 164, 178);
                SetResultView(false);
            }
            else if (judge && currentCode != null && !playgroundMode)
            {
                if (result.Output.Contains("SVSPRINT_PASS"))
                {
                    codeStatus.Text = T("tests_passed") + (!String.IsNullOrEmpty(result.VcdText) ? " · VCD" : "");
                    codeStatus.ForeColor = Palette.Cyan;
                    console.ForeColor = Color.FromArgb(154, 236, 201);
                    CompleteExercise(currentCode.Id, 80);
                    ProgressStore.Save(progress);
                    UpdateProgressUi();
                    submitCodeButton.Text = T("judge_again");
                }
                else
                {
                    codeStatus.Text = T("tests_failed");
                    codeStatus.ForeColor = Palette.Red;
                    console.ForeColor = Color.FromArgb(255, 164, 178);
                }
            }
            else
            {
                codeStatus.Text = T("run_done") + (!String.IsNullOrEmpty(result.VcdText) ? " · " + waveform.SignalCount + " signals" : "");
                codeStatus.ForeColor = Palette.Cyan;
                console.ForeColor = Color.FromArgb(154, 236, 201);
            }

            runButton.Enabled = true;
            submitCodeButton.Enabled = true;
            resetCodeButton.Enabled = true;
            playgroundButton.Enabled = true;
        }

        private void ResetCode(object sender, EventArgs e)
        {
            LoadCodeExercise();
        }

        private void CompleteExercise(string id, int xp)
        {
            if (!progress.Completed.Contains(id))
            {
                progress.Completed.Add(id);
                progress.XP += xp;
            }
        }

        private void UpdateProgressUi()
        {
            int total = lessons.Sum(delegate(Lesson l) { return l.Exercises.Count; });
            int completed = progress.Completed.Count(delegate(string id) { return lessons.Any(delegate(Lesson l) { return l.Exercises.Any(delegate(Exercise e) { return e.Id == id; }); }); });
            int percent = total == 0 ? 0 : (int)Math.Round(100.0 * completed / total);
            overallProgress.Value = percent;
            progressText.Text = completed + " / " + total + "  ·  " + percent + "%";
            xpLabel.Text = progress.XP + " XP";
            streakLabel.Text = isEnglish ? "🔥 " + progress.Streak + " day streak" : "🔥 " + progress.Streak + " 天连续";

            for (int i = 0; i < lessonButtons.Count; i++)
            {
                int lessonDone = lessons[i].Exercises.Count(delegate(Exercise e) { return progress.Completed.Contains(e.Id); });
                if (lessonDone == lessons[i].Exercises.Count && i != lessonIndex)
                    lessonButtons[i].ForeColor = Palette.Cyan;
            }
        }

        private void ResetProgress(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(T("reset_confirm"), T("reset_title"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            ProgressStore.Reset();
            progress = new AppProgress();
            progress.Language = isEnglish ? "en" : "zh";
            TouchStudyDate();
            LoadLesson(lessonIndex);
            UpdateProgressUi();
        }

        private void HandleShortcuts(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                SetMode("code");
                e.SuppressKeyPress = true;
                Task ignoredRun = RunCode(false);
            }
            else if (e.Control && e.KeyCode == Keys.Enter)
            {
                if (mode == "code")
                {
                    Task ignoredJudge = RunCode(true);
                }
                else if (mode == "practice") SubmitAnswer(sender, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.D1) SetMode("learn");
            else if (e.Control && e.KeyCode == Keys.D2) SetMode("practice");
            else if (e.Control && e.KeyCode == Keys.D3) SetMode("code");
        }

        private string T(string key)
        {
            return I18n.Get(key, isEnglish);
        }

        private void Localize(Control control, string key)
        {
            control.Tag = "i18n:" + key;
            control.Text = T(key);
        }

        private void ApplyLanguage()
        {
            Text = T("app_title");
            ApplyLocalizedControls(this);
            if (languageButton != null) languageButton.Text = isEnglish ? "中文" : "ENGLISH";
            if (simText != null) simText.Text = String.IsNullOrEmpty(Simulator.ToolPath) ? T("sim_missing") : T("sim_ready");
            if (waveform != null) waveform.SetEmptyText(T("wave_empty"));
            UpdateProgressUi();
        }

        private void ApplyLocalizedControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                string tag = control.Tag as string;
                if (tag != null && tag.StartsWith("i18n:")) control.Text = T(tag.Substring(5));
                if (control.HasChildren) ApplyLocalizedControls(control);
            }
        }

        private void ToggleLanguage(object sender, EventArgs e)
        {
            string savedCode = editor == null ? "" : editor.Code;
            isEnglish = !isEnglish;
            progress.Language = isEnglish ? "en" : "zh";
            ProgressStore.Save(progress);
            ApplyLanguage();
            LoadLesson(lessonIndex);
            if (editor != null && mode == "code") editor.Code = savedCode;
            SetMode(mode);
        }

        private static string Pick(bool english, string zh, string en)
        {
            return english && !String.IsNullOrWhiteSpace(en) ? en : (zh ?? "");
        }

        private string LessonTitle(Lesson lesson) { return Pick(isEnglish, lesson.Title, lesson.TitleEn); }
        private string LessonTrack(Lesson lesson) { return Pick(isEnglish, lesson.Track, lesson.TrackEn); }
        private string LessonSubtitle(Lesson lesson) { return Pick(isEnglish, lesson.Subtitle, lesson.SubtitleEn); }
        private string LessonBodyText(Lesson lesson) { return Pick(isEnglish, lesson.Body, lesson.BodyEn); }
        private string LessonBook(Lesson lesson) { return Pick(isEnglish, lesson.BookRef, lesson.BookRefEn); }
        private string[] LessonTakeaways(Lesson lesson)
        {
            return isEnglish && lesson.TakeawaysEn != null ? lesson.TakeawaysEn : lesson.Takeaways;
        }
        private string ExerciseTitleText(Exercise ex) { return Pick(isEnglish, ex.Title, ex.TitleEn); }
        private string ExercisePromptText(Exercise ex) { return Pick(isEnglish, ex.Prompt, ex.PromptEn); }
        private string ExerciseExplanation(Exercise ex) { return Pick(isEnglish, ex.Explanation, ex.ExplanationEn); }
        private string ExerciseHint(Exercise ex) { return Pick(isEnglish, ex.Hint, ex.HintEn); }
        private string ExerciseTag(Exercise ex) { return Pick(isEnglish, ex.Tag, ex.TagEn); }
        private string ExerciseDifficulty(Exercise ex)
        {
            if (!isEnglish) return ex.Difficulty;
            if (ex.Difficulty == "基础") return "Basic";
            if (ex.Difficulty == "中等") return "Intermediate";
            if (ex.Difficulty == "进阶") return "Advanced";
            return ex.Difficulty;
        }
        private string[] ExerciseOptions(Exercise ex)
        {
            return isEnglish && ex.OptionsEn != null && ex.OptionsEn.Length > 0 ? ex.OptionsEn : ex.Options;
        }

        private void TogglePlayground(object sender, EventArgs e)
        {
            playgroundMode = !playgroundMode;
            LoadCodeExercise();
        }

        private void SetResultView(bool showWave)
        {
            waveform.Visible = showWave;
            console.Visible = !showWave;
            if (showWave) waveform.BringToFront(); else console.BringToFront();
            outputTabButton.SetColors(showWave ? Palette.Surface2 : Palette.Cyan, showWave ? Color.FromArgb(43, 52, 75) : Color.FromArgb(100, 239, 214), showWave ? Palette.Muted : Palette.Canvas);
            waveTabButton.SetColors(showWave ? Palette.Cyan : Palette.Surface2, showWave ? Color.FromArgb(100, 239, 214) : Color.FromArgb(43, 52, 75), showWave ? Palette.Canvas : Palette.Muted);
        }

        private void AdjustSplitters()
        {
            if (contentHost == null) return;
            learnView.PerformLayout();
            practiceView.PerformLayout();
            codeView.PerformLayout();
        }

        private static Label MakeLabel(string text, float size, Color color, bool semibold)
        {
            Label label = new Label();
            label.Text = text;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.Font = new Font(semibold ? "Segoe UI Semibold" : "Segoe UI", size);
            label.AutoEllipsis = true;
            return label;
        }
    }
}
