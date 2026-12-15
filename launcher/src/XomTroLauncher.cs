// Xom Tro Viet Hoa - Launcher tai va cai Viet hoa (WinForms, .NET Framework 4.x, C# 5).
// Danh sach game doc tu catalog.json (tren mang, hoac file catalog.json dat canh exe de thu).
// Moi du lieu cua launcher nam o %LOCALAPPDATA%\XomTroVietHoa:
//   catalog.json (ban luu), cai_dat.json (thu muc game da chon), anh\, tai\<id>\ (goi zip da tai = ban luu Viet hoa),
//   sao_luu\<id>\ (file goc cua game truoc khi cai), da_cai\<id>.json (ghi lai moi file da dung toi de go cho sach).
// Bien dich: build.py
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Xóm Trọ Việt Hóa - Launcher")]
[assembly: AssemblyProduct("Xóm Trọ Việt Hóa")]
[assembly: AssemblyDescription("Tải và cài bản Việt hóa game của Xóm Trọ Việt Hóa")]
[assembly: AssemblyCompany("Xóm Trọ Việt Hóa")]
[assembly: AssemblyCopyright("© 2026 Xóm Trọ Việt Hóa")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: System.Runtime.InteropServices.ComVisible(false)]

public static class Program
{
    public const string PHIEN_BAN = "1.0.0";
    // Link catalog tren mang. De trong thi chi dung catalog.json canh exe hoac ban da luu.
    public const string CATALOG_URL = "https://raw.githubusercontent.com/boyli900bt/XomTroVietHoa/main/catalog.json";

    [STAThread]
    public static void Main(string[] args)
    {
        try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
        try { SetProcessDPIAware(); } catch { }
        if (args.Length >= 1 && args[0] == "--thu") { ThuKhongGiaoDien(args); return; }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += delegate (object s, ThreadExceptionEventArgs e) { BaoLoi(e.Exception); };
        AppDomain.CurrentDomain.UnhandledException += delegate (object s, UnhandledExceptionEventArgs e) { BaoLoi(e.ExceptionObject as Exception); };
        string chon = null, dir = null;
        if (args.Length >= 3 && args[0] == "--chon") { chon = args[1]; dir = args[2]; }
        if (args.Length >= 3 && args[0] == "--chup") { var mf = new MainForm(null, null); mf.ChupThu(args[1], args[2], args.Length > 3 && args[3] == "nho"); Application.Run(mf); return; }
        Application.Run(new MainForm(chon, dir));
    }

    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    static void BaoLoi(Exception e)
    {
        try { Directory.CreateDirectory(Kho.Goc); File.WriteAllText(Path.Combine(Kho.Goc, "loi.txt"), DateTime.Now + "\r\n" + e, new UTF8Encoding(true)); } catch { }
        MessageBox.Show("Launcher gặp lỗi:\n" + (e != null ? e.Message : "?") + "\n\nChi tiết lưu ở " + Path.Combine(Kho.Goc, "loi.txt") + ". Hãy gửi file này lên Discord để nhóm sửa.", "Xóm Trọ Việt Hóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // --thu <cai|go|don|tim|trangthai> <id|-> <thu muc|-> <file nhat ky>
    static void ThuKhongGiaoDien(string[] a)
    {
        var sb = new StringBuilder(); Action<string> log = s => sb.AppendLine(s);
        try
        {
            var cat = Kho.DocCatalog(log);
            GameInfo g = a[2] == "-" ? null : cat.games.First(x => x.id == a[2]);
            string dir = a[3] == "-" ? null : a[3];
            if (a[1] == "cai") { string z = CaiDat.TaiGoi(g, log, null); log("KQ=" + CaiDat.Cai(g, dir, z, log)); }
            else if (a[1] == "go") log("KQ=" + CaiDat.Go(g.id, log));
            else if (a[1] == "trangthai") log("KQ=" + CaiDat.TrangThai(g, dir));
            else if (a[1] == "kiem") { log("build steam: " + (CaiDat.BuildSteam(g, dir) ?? "-")); log("KQ=" + (CaiDat.KiemPhienBan(g, dir) ?? "KHOP")); }
            else if (a[1] == "tim") { var kq = TimGame.Tim(cat.games, log); foreach (var kv in kq) log(kv.Key + " = " + kv.Value); }
            else if (a[1] == "don") { var ds = CaiDat.DanhSachMoCoi(cat); log("mo coi: " + string.Join(", ", ds.Select(r => r.id))); log("KQ=" + CaiDat.Don(ds, true, cat, log)); }
        }
        catch (Exception e) { log("LOI: " + e); }
        File.WriteAllText(a[4], sb.ToString(), new UTF8Encoding(true));
    }
}

// ---------------------------------------------------------------- du lieu
public class Catalog { public string phien_ban_catalog = "", bao_loi = "", link_de_xuat = "", link_cap_nhat = ""; public string launcher_ban = "", launcher_url = ""; public List<GameInfo> games = new List<GameInfo>(); }
public class GameInfo
{
    public string id = "", ten = "", ban = "", ngay = "", the_loai = "", mo_ta = "", anh = "", anh_doc = "", anh_nen = "", sau_khi_cai = "";
    public string phien_ban_game = "", build_steam = "";
    public List<Kiem> kiem = new List<Kiem>();
    public string gioi_thieu = "", nha_phat_trien = "", nha_phat_hanh = "", ngay_ra_mat = "", the_loai_steam = "", link_steam = "", web = "";
    public List<string> anh_chup = new List<string>(), anh_chup_lon = new List<string>();
    public int appid;
    public List<string> dau_hieu = new List<string>(), thu_muc_steam = new List<string>();
    public Goi tai = new Goi();
    public List<Buoc> cai = new List<Buoc>();
    public bool LaTrinhCaiRieng { get { return cai.Any(b => b.kieu == "chay"); } }
}
public class Goi { public string file = "", url = "", sha256 = ""; public long size; }
public class Kiem { public string tep = ""; public List<string> sha256 = new List<string>(); }
public class Buoc { public string kieu = "", tu = "", den = "", goc = "", them = "", zip = "", trong_zip = "", exe = ""; }
public class BanGhi
{
    public string id = "", ten = "", ban = "", thu_muc = "", ngay = "";
    public List<string> dau_hieu = new List<string>(), thu_muc_tao = new List<string>();
    public List<Tep> tep = new List<Tep>();
}
public class Tep { public string dich = "", sao_luu = ""; public bool moi, trung; public long size, mtime; }

// ---------------------------------------------------------------- noi luu tru
public static class Kho
{
    public static readonly string Goc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XomTroVietHoa");
    public static string Anh { get { return Dir("anh"); } }
    public static string Tai(string id) { return Dir(Path.Combine("tai", id)); }
    public static string SaoLuu(string id) { return Dir(Path.Combine("sao_luu", id)); }
    public static string DaCai { get { return Dir("da_cai"); } }
    static string Dir(string r) { string d = Path.Combine(Goc, r); Directory.CreateDirectory(d); return d; }

    public static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

    public static Catalog DocCatalog(Action<string> log)
    {
        string luu = Path.Combine(Dir(""), "catalog.json");
        string canh = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "catalog.json");
        string text = null;
        if (File.Exists(canh)) { text = File.ReadAllText(canh, Encoding.UTF8); log("Dùng catalog.json cạnh launcher."); }
        else if (Program.CATALOG_URL.Length > 0)
        {
            try
            {
                using (var wc = new WebClient { Encoding = Encoding.UTF8 })
                {
                    wc.Headers[HttpRequestHeader.UserAgent] = "XomTroVietHoa-Launcher/" + Program.PHIEN_BAN;
                    wc.Headers[HttpRequestHeader.CacheControl] = "no-cache";
                    text = wc.DownloadString(Program.CATALOG_URL);
                }
                Json.Deserialize<Catalog>(text);
                File.WriteAllText(luu, text, new UTF8Encoding(false));
            }
            catch (Exception e) { log("Không tải được danh sách game mới (" + e.Message + "), dùng bản đã lưu."); text = null; }
        }
        if (text == null && File.Exists(luu)) text = File.ReadAllText(luu, Encoding.UTF8);
        if (text == null) throw new Exception("Chưa có danh sách game. Hãy kiểm tra kết nối mạng rồi mở lại launcher.");
        var c = Json.Deserialize<Catalog>(text);
        if (c.games == null) c.games = new List<GameInfo>();
        foreach (var g in c.games)
        {
            if (g.dau_hieu == null) g.dau_hieu = new List<string>();
            if (g.thu_muc_steam == null) g.thu_muc_steam = new List<string>();
            if (g.cai == null) g.cai = new List<Buoc>();
            if (g.tai == null) g.tai = new Goi();
            if (g.kiem == null) g.kiem = new List<Kiem>(); foreach (var k in g.kiem) if (k.sha256 == null) k.sha256 = new List<string>();
            if (g.phien_ban_game == null) g.phien_ban_game = ""; if (g.build_steam == null) g.build_steam = "";
            if (g.anh_chup == null) g.anh_chup = new List<string>(); if (g.anh_chup_lon == null) g.anh_chup_lon = new List<string>();
        }
        return c;
    }

    public static Dictionary<string, string> DocCaiDat()
    {
        string p = Path.Combine(Dir(""), "cai_dat.json");
        try { if (File.Exists(p)) return Json.Deserialize<Dictionary<string, string>>(File.ReadAllText(p, Encoding.UTF8)) ?? new Dictionary<string, string>(); } catch { }
        return new Dictionary<string, string>();
    }
    public static void LuuCaiDat(Dictionary<string, string> d)
    {
        try { File.WriteAllText(Path.Combine(Dir(""), "cai_dat.json"), Json.Serialize(d), new UTF8Encoding(false)); } catch { }
    }

    public static BanGhi DocBanGhi(string id)
    {
        string p = Path.Combine(DaCai, id + ".json");
        if (!File.Exists(p)) return null;
        try
        {
            var r = Json.Deserialize<BanGhi>(File.ReadAllText(p, Encoding.UTF8));
            if (r.tep == null) r.tep = new List<Tep>(); if (r.dau_hieu == null) r.dau_hieu = new List<string>(); if (r.thu_muc_tao == null) r.thu_muc_tao = new List<string>();
            return r;
        }
        catch { return null; }
    }
    public static void LuuBanGhi(BanGhi r) { File.WriteAllText(Path.Combine(DaCai, r.id + ".json"), Json.Serialize(r), new UTF8Encoding(false)); }
    public static void XoaBanGhi(string id) { string p = Path.Combine(DaCai, id + ".json"); if (File.Exists(p)) File.Delete(p); }
    public static List<BanGhi> MoiBanGhi()
    {
        var l = new List<BanGhi>();
        foreach (var f in Directory.GetFiles(DaCai, "*.json")) { var r = DocBanGhi(Path.GetFileNameWithoutExtension(f)); if (r != null) l.Add(r); }
        return l;
    }

    public static long DungLuong(string dir)
    {
        try { return Directory.Exists(dir) ? new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0; } catch { return 0; }
    }
    public static string MB(long b) { return b >= 1 << 30 ? (b / 1073741824.0).ToString("0.0") + " GB" : b >= 1 << 20 ? (b / 1048576.0).ToString("0.0") + " MB" : (b / 1024.0).ToString("0") + " KB"; }
}

// ---------------------------------------------------------------- tim game tren may
public static class TimGame
{
    public static bool HopLe(List<string> dauHieu, string dir)
    {
        if (string.IsNullOrEmpty(dir)) return false;
        try
        {
            if (!Directory.Exists(dir)) return false;
            foreach (var d in dauHieu)
            {
                if (d.Contains("*")) { if (Directory.GetFiles(dir, d).Length == 0) return false; continue; }  // vd "*.exe": phai co file chay
                string p = Path.Combine(dir, d.Replace('/', '\\'));
                if (!File.Exists(p) && !Directory.Exists(p)) return false;
            }
            return true;
        }
        catch { return false; }
    }

    public static List<string> ThuVienSteam()
    {
        var kq = new List<string>();
        try
        {
            string steam = null;
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")) if (k != null) steam = k.GetValue("SteamPath") as string;
            if (steam == null)
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam")) if (k != null) steam = k.GetValue("InstallPath") as string;
            if (steam == null) return kq;
            steam = steam.Replace('/', '\\'); kq.Add(steam);
            string vdf = Path.Combine(steam, @"steamapps\libraryfolders.vdf");
            if (File.Exists(vdf))
                foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                    kq.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
        }
        catch { }
        return kq.Select(DepDuong).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    // "c:\program files (x86)\steam" (Steam luu chu thuong) -> dung hoa thuong nhu tren dia
    static string DepDuong(string p)
    {
        try
        {
            var d = new DirectoryInfo(p); if (!d.Exists) return p;
            var parts = new List<string>();
            for (var x = d; x.Parent != null; x = x.Parent) { var c = x.Parent.GetDirectories(x.Name); parts.Insert(0, c.Length > 0 ? c[0].Name : x.Name); }
            return Path.Combine(d.Root.FullName.ToUpperInvariant(), Path.Combine(parts.ToArray()));
        }
        catch { return p; }
    }

    static readonly HashSet<string> BoQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "Windows", "$Recycle.Bin", "System Volume Information", "ProgramData", "AppData", "node_modules", ".git", "Recovery",
        "PerfLogs", "WindowsApps", "Microsoft", "Common Files", "Windows Defender", "WindowsPowerShell", "Package Cache", "Config.Msi", "$WinREAgent", "XomTroVietHoa" };

    // Tim thu muc cai cua cac game: Steam truoc, sau do quet cac o dia (sau 4 cap thu muc).
    public static Dictionary<string, string> Tim(IEnumerable<GameInfo> games, Action<string> log)
    {
        var kq = new Dictionary<string, string>();
        var con = games.Where(g => !g.LaTrinhCaiRieng || g.dau_hieu.Count > 0).ToList();
        foreach (var lib in ThuVienSteam())
        {
            foreach (var g in con)
            {
                if (kq.ContainsKey(g.id)) continue;
                var ung = new List<string>();
                if (g.appid > 0)
                {
                    try
                    {
                        string acf = Path.Combine(lib, @"steamapps\appmanifest_" + g.appid + ".acf");
                        if (File.Exists(acf))
                        {
                            var m = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s+\"([^\"]+)\"");
                            if (m.Success) ung.Add(Path.Combine(lib, @"steamapps\common", m.Groups[1].Value));
                        }
                    }
                    catch { }
                }
                foreach (var t in g.thu_muc_steam) ung.Add(Path.Combine(lib, @"steamapps\common", t));
                foreach (var d in ung) if (HopLe(g.dau_hieu, d)) { kq[g.id] = d; break; }
            }
        }
        con = con.Where(g => !kq.ContainsKey(g.id) && g.dau_hieu.Count > 0).ToList();
        if (con.Count == 0) return kq;
        if (log != null) log("Đang dò game trên các ổ đĩa...");
        var het = DateTime.Now.AddSeconds(40);
        foreach (var o in DriveInfo.GetDrives())
        {
            try { if (o.DriveType != DriveType.Fixed || !o.IsReady) continue; } catch { continue; }
            var hang = new Queue<KeyValuePair<string, int>>();
            hang.Enqueue(new KeyValuePair<string, int>(o.RootDirectory.FullName, 0));
            while (hang.Count > 0 && con.Count > 0 && DateTime.Now < het)
            {
                var x = hang.Dequeue();
                string[] con_ten;
                try { con_ten = Directory.GetFileSystemEntries(x.Key); } catch { continue; }
                var ten = new HashSet<string>(con_ten.Select(Path.GetFileName), StringComparer.OrdinalIgnoreCase);
                for (int i = con.Count - 1; i >= 0; i--)
                {
                    var g = con[i];
                    string dau = g.dau_hieu[0].Replace('\\', '/').Split('/')[0];
                    if (ten.Contains(dau) && HopLe(g.dau_hieu, x.Key)) { kq[g.id] = x.Key; con.RemoveAt(i); }
                }
                if (x.Value >= 4) continue;
                foreach (var c in con_ten)
                {
                    string n = Path.GetFileName(c);
                    if (BoQua.Contains(n) || n.StartsWith("$") || n.StartsWith(".")) continue;
                    try { var a = File.GetAttributes(c); if ((a & FileAttributes.Directory) == 0 || (a & FileAttributes.ReparsePoint) != 0) continue; } catch { continue; }
                    hang.Enqueue(new KeyValuePair<string, int>(c, x.Value + 1));
                }
            }
        }
        return kq;
    }
}

// ---------------------------------------------------------------- tai, cai, go, don
public static class CaiDat
{
    public static string ShaFile(string p) { using (var h = SHA256.Create()) using (var f = File.OpenRead(p)) return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant(); }

    // "ban 2.07.00, build 27279318" (thieu cai nao thi bo cai do)
    public static string MoTaBanGame(GameInfo g)
    {
        string s = g.phien_ban_game.Length > 0 ? "bản " + g.phien_ban_game : "";
        if (g.build_steam.Length > 0) s += (s.Length > 0 ? ", " : "") + "build " + g.build_steam;
        return s;
    }

    // build Steam cua game dang cai (doc appmanifest trong thu vien Steam chua thu muc game), khong phai Steam thi null
    public static string BuildSteam(GameInfo g, string dir)
    {
        try
        {
            if (g.appid <= 0 || string.IsNullOrEmpty(dir)) return null;
            var d = new DirectoryInfo(dir);
            if (d.Parent == null || d.Parent.Parent == null || !d.Parent.Name.Equals("common", StringComparison.OrdinalIgnoreCase) || !d.Parent.Parent.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase)) return null;
            string acf = Path.Combine(d.Parent.Parent.FullName, "appmanifest_" + g.appid + ".acf");
            if (!File.Exists(acf)) return null;
            var m = Regex.Match(File.ReadAllText(acf), "\"buildid\"\\s+\"(\\d+)\"");
            return m.Success ? m.Groups[1].Value : null;
        }
        catch { return null; }
    }

    // Kiem game tren may co dung phien ban ban Viet hoa da lam khong. Tra ve null neu khop (hoac khong co gi de kiem), nguoc lai la loi canh bao.
    public static string KiemPhienBan(GameInfo g, string dir)
    {
        string mo = MoTaBanGame(g), cho = mo.Length > 0 ? " Bản Việt hóa này làm cho game " + mo + "." : "";
        string bd = BuildSteam(g, dir);
        if (bd != null && g.build_steam.Length > 0)
            return bd == g.build_steam ? null : "Game trên máy bạn đang ở build " + bd + "." + cho + " Có thể game vừa cập nhật nên bản Việt hóa chưa theo kịp.";
        foreach (var k in g.kiem)
        {
            string f = Duong(k.tep, dir);
            if (!File.Exists(f)) return "Thư mục game thiếu file " + k.tep.Substring(k.tep.IndexOf(':') + 1) + ", có thể đây là bản game khác." + cho;
            if (!k.sha256.Contains(ShaFile(f))) return "File " + Path.GetFileName(f) + " của game khác với bản mà nhóm đã dịch." + cho + " Có thể game đã cập nhật lên bản mới.";
        }
        return null;
    }

    // Tai goi zip ve tai\<id>\ (co roi va dung sha thi dung lai). Tra ve duong dan zip.
    public static string TaiGoi(GameInfo g, Action<string> log, Action<long, long> tienDo)
    {
        string dich = Path.Combine(Kho.Tai(g.id), g.tai.file);
        if (File.Exists(dich) && new FileInfo(dich).Length == g.tai.size && (g.tai.sha256.Length == 0 || ShaFile(dich) == g.tai.sha256))
        { log("Đã có sẵn gói Việt hóa " + g.ban + " trong máy, không cần tải lại."); return dich; }
        string tam = dich + ".part";
        // xoa goi cu (ban khac), giu lai file .part dang tai do de tai tiep
        foreach (var cu in Directory.GetFiles(Kho.Tai(g.id))) if (!cu.Equals(tam, StringComparison.OrdinalIgnoreCase)) { try { File.Delete(cu); } catch { } }
        long da = File.Exists(tam) ? new FileInfo(tam).Length : 0;
        if (da > g.tai.size) { File.Delete(tam); da = 0; }
        log(da > 0 ? "Tải tiếp gói Việt hóa từ " + Kho.MB(da) + " / " + Kho.MB(g.tai.size) + "..." : "Đang tải gói Việt hóa (" + Kho.MB(g.tai.size) + ")...");
        const int SO_LAN = 8;
        for (int lan = 1; da < g.tai.size || g.tai.size == 0; lan++)
        {
            try
            {
                var req = WebRequest.Create(g.tai.url);
                var http = req as HttpWebRequest;
                if (http != null)
                {
                    http.UserAgent = "XomTroVietHoa-Launcher/" + Program.PHIEN_BAN; http.Timeout = 30000; http.ReadWriteTimeout = 30000;
                    http.AllowAutoRedirect = true; http.KeepAlive = false;
                    if (da > 0) http.AddRange(da);
                }
                using (var resp = req.GetResponse())
                {
                    var hr = resp as HttpWebResponse;
                    // may chu khong cho tai tiep -> tai lai tu dau
                    if (da > 0 && (hr == null || hr.StatusCode != HttpStatusCode.PartialContent)) da = 0;
                    using (var src = resp.GetResponseStream())
                    using (var dst = new FileStream(tam, da > 0 ? FileMode.Append : FileMode.Create, FileAccess.Write))
                    {
                        var buf = new byte[1 << 18]; int n; var moc = DateTime.MinValue;
                        while ((n = src.Read(buf, 0, buf.Length)) > 0)
                        {
                            dst.Write(buf, 0, n); da += n;
                            if (tienDo != null && (DateTime.Now - moc).TotalMilliseconds > 150) { tienDo(da, g.tai.size); moc = DateTime.Now; }
                        }
                    }
                }
                if (tienDo != null) tienDo(da, g.tai.size);
                if (g.tai.size == 0 || da >= g.tai.size) break;
                throw new IOException("Kết nối bị ngắt giữa chừng.");
            }
            catch (Exception e)
            {
                if (!(e is WebException) && !(e is IOException)) throw;
                var we = e as WebException; var r404 = we != null ? we.Response as HttpWebResponse : null;
                if (r404 != null && (int)r404.StatusCode == 404) throw new Exception("Không tìm thấy gói Việt hóa trên máy chủ. Hãy báo lỗi cho nhóm.");
                if (lan >= SO_LAN) throw new Exception("Mạng chập chờn, đã thử " + SO_LAN + " lần vẫn chưa tải xong (" + Kho.MB(da) + " / " + Kho.MB(g.tai.size) + "). Bấm Cài lại để tải tiếp từ chỗ đang dừng.");
                log("Mất kết nối ở " + Kho.MB(da) + ", thử lại (" + lan + "/" + (SO_LAN - 1) + ")...");
                Thread.Sleep(Math.Min(15000, 2000 * lan));
                if (File.Exists(tam)) da = new FileInfo(tam).Length;
            }
        }
        if (g.tai.sha256.Length > 0 && ShaFile(tam) != g.tai.sha256) { File.Delete(tam); throw new Exception("Gói tải về bị lỗi (không khớp mã kiểm tra). Hãy thử tải lại."); }
        if (File.Exists(dich)) File.Delete(dich);
        File.Move(tam, dich);
        log("Tải xong.");
        return dich;
    }

    // Thu muc goc cho cac duong dan "game:...", "documents:...", "locallow:..."
    public static string Duong(string spec, string game)
    {
        int i = spec.IndexOf(':');
        string loai = spec.Substring(0, i), rel = spec.Substring(i + 1).Replace('/', '\\');
        string goc;
        if (loai == "game") goc = game;
        else if (loai == "documents") goc = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        else if (loai == "locallow") goc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @"AppData\LocalLow");
        else if (loai == "appdata") goc = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        else if (loai == "localappdata") goc = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        else throw new Exception("Catalog sai: không hiểu vị trí " + spec);
        return Path.Combine(goc, rel);
    }

    public static bool GameDangChay(string dir)
    {
        try
        {
            string d = Path.GetFullPath(dir).TrimEnd('\\') + "\\";
            foreach (var p in Process.GetProcesses())
            {
                try { var f = p.MainModule.FileName; if (f.StartsWith(d, StringComparison.OrdinalIgnoreCase)) return true; } catch { }
            }
        }
        catch { }
        return false;
    }

    // ---- trang thai: khong_thay | chua | da_cai | co_ban_moi | bi_ghi_de | mo_coi
    public static string TrangThai(GameInfo g, string dir)
    {
        var r = Kho.DocBanGhi(g.id);
        if (r != null)
        {
            if (!TimGame.HopLe(r.dau_hieu, r.thu_muc)) return "mo_coi";
            if (r.ban != g.ban) return "co_ban_moi";
            foreach (var t in r.tep) if (!Khop(t)) return "bi_ghi_de";
            return "da_cai";
        }
        return TimGame.HopLe(g.dau_hieu, dir) ? "chua" : "khong_thay";
    }

    static bool Khop(Tep t)
    {
        try { var fi = new FileInfo(t.dich); return fi.Exists && fi.Length == t.size && fi.LastWriteTimeUtc.Ticks == t.mtime; } catch { return false; }
    }

    static void DanhDau(Tep t) { var fi = new FileInfo(t.dich); t.size = fi.Length; t.mtime = fi.LastWriteTimeUtc.Ticks; }

    static string Ten(ZipArchiveEntry e) { return e.FullName.Replace('\\', '/'); }

    static bool GiongNhau(ZipArchiveEntry e, string file)
    {
        var fi = new FileInfo(file);
        if (!fi.Exists || fi.Length != e.Length) return false;
        using (var h1 = SHA256.Create()) using (var h2 = SHA256.Create()) using (var a = e.Open()) using (var b = File.OpenRead(file))
            return h1.ComputeHash(a).SequenceEqual(h2.ComputeHash(b));
    }

    // Chuan bi ghi 1 file: sao luu ban goc (neu co), ghi nho thu muc moi tao.
    static Tep ChuanBi(BanGhi r, string dich, bool daGiong)
    {
        var t = new Tep { dich = dich };
        if (File.Exists(dich))
        {
            if (daGiong) t.trung = true;
            else
            {
                string sl = Path.Combine(Kho.SaoLuu(r.id), r.tep.Count.ToString("D4") + "_" + Path.GetFileName(dich));
                File.Copy(dich, sl, true); t.sao_luu = sl;
            }
        }
        else
        {
            t.moi = true;
            var moi = new List<string>();
            for (string d = Path.GetDirectoryName(dich); d != null && !Directory.Exists(d); d = Path.GetDirectoryName(d)) moi.Add(d);
            foreach (var d in moi) if (!r.thu_muc_tao.Contains(d, StringComparer.OrdinalIgnoreCase)) r.thu_muc_tao.Add(d);
            Directory.CreateDirectory(Path.GetDirectoryName(dich));
        }
        return t;
    }

    static void ChepRa(ZipArchiveEntry e, string dich)
    {
        string tam = dich + ".xomtro_tmp";
        using (var s = e.Open()) using (var f = File.Create(tam)) s.CopyTo(f);
        if (File.Exists(dich)) { File.SetAttributes(dich, FileAttributes.Normal); File.Delete(dich); }
        File.Move(tam, dich);
    }

    public static bool Cai(GameInfo g, string dir, string zipPath, Action<string> log)
    {
        if (!TimGame.HopLe(g.dau_hieu, dir)) { log("DỪNG: thư mục này không phải thư mục cài " + g.ten + "."); return false; }
        if (g.LaTrinhCaiRieng)
        {
            var b = g.cai.First(x => x.kieu == "chay");
            string exe = Path.Combine(Kho.Tai(g.id), b.exe);
            using (var za = new ZipArchive(File.OpenRead(zipPath), ZipArchiveMode.Read))
            {
                var e = za.Entries.First(x => Ten(x) == b.exe);
                if (!File.Exists(exe) || new FileInfo(exe).Length != e.Length) ChepRa(e, exe);
            }
            log("Mở trình cài riêng của " + g.ten + "...");
            Process.Start(new ProcessStartInfo(exe, "\"" + dir + "\"") { UseShellExecute = true });
            return true;
        }
        if (Kho.DocBanGhi(g.id) != null) { log("Gỡ bản đang cài trước..."); Go(g.id, log); }

        var r = new BanGhi { id = g.id, ten = g.ten, ban = g.ban, thu_muc = dir, ngay = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), dau_hieu = g.dau_hieu.ToList() };
        try { Directory.Delete(Kho.SaoLuu(g.id), true); } catch { }
        int n = 0;
        using (var za = new ZipArchive(File.OpenRead(zipPath), ZipArchiveMode.Read))
        {
            var ds = za.Entries.Where(e => !Ten(e).EndsWith("/") && e.Name.Length > 0).ToList();
            foreach (var b in g.cai)
            {
                if (b.kieu == "chep")
                {
                    var cap = new List<KeyValuePair<ZipArchiveEntry, string>>();
                    string goc = Duong(b.den, dir);
                    if (b.tu.EndsWith("/")) { foreach (var e in ds) if (Ten(e).StartsWith(b.tu, StringComparison.OrdinalIgnoreCase)) cap.Add(new KeyValuePair<ZipArchiveEntry, string>(e, Path.Combine(goc, Ten(e).Substring(b.tu.Length).Replace('/', '\\')))); }
                    else { var e = ds.FirstOrDefault(x => Ten(x) == b.tu); if (e != null) cap.Add(new KeyValuePair<ZipArchiveEntry, string>(e, goc)); }
                    foreach (var kv in cap)
                    {
                        var t = ChuanBi(r, kv.Value, GiongNhau(kv.Key, kv.Value));
                        r.tep.Add(t); Kho.LuuBanGhi(r);
                        if (!t.trung) ChepRa(kv.Key, kv.Value);
                        DanhDau(t); Kho.LuuBanGhi(r); n++;
                    }
                }
                else if (b.kieu == "noi")
                {
                    // file = ban goc + phan them (vd font Frostpunk). Neu file dang co san phan them o cuoi thi cat ra de lay lai ban goc.
                    string dich = Duong(b.goc, dir);
                    if (!File.Exists(dich)) { log("DỪNG: thiếu " + dich); return false; }
                    byte[] them; using (var s = ds.First(x => Ten(x) == b.them).Open()) using (var ms = new MemoryStream()) { s.CopyTo(ms); them = ms.ToArray(); }
                    long goc = new FileInfo(dich).Length;
                    if (goc >= them.Length)
                    {
                        var cuoi = new byte[them.Length];
                        using (var f = File.OpenRead(dich)) { f.Seek(goc - them.Length, SeekOrigin.Begin); int d = 0; while (d < cuoi.Length) d += f.Read(cuoi, d, cuoi.Length - d); }
                        if (cuoi.SequenceEqual(them)) { log("  " + Path.GetFileName(dich) + " đã có phần Việt hóa từ trước, lấy lại bản gốc."); goc -= them.Length; }
                    }
                    var t = ChuanBi(r, dich, false);
                    using (var f = new FileStream(t.sao_luu, FileMode.Open)) f.SetLength(goc);
                    r.tep.Add(t); Kho.LuuBanGhi(r);
                    string tam = dich + ".xomtro_tmp";
                    using (var o = File.Create(tam)) { using (var s = File.OpenRead(t.sao_luu)) s.CopyTo(o); o.Write(them, 0, them.Length); }
                    File.Delete(dich); File.Move(tam, dich);
                    DanhDau(t); Kho.LuuBanGhi(r); n++;
                }
                else if (b.kieu == "vao_zip")
                {
                    string dich = Duong(b.zip, dir);
                    if (!File.Exists(dich)) { log("DỪNG: thiếu " + dich); return false; }
                    var t = ChuanBi(r, dich, false);
                    r.tep.Add(t); Kho.LuuBanGhi(r);
                    using (var dz = new ZipArchive(new FileStream(dich, FileMode.Open, FileAccess.ReadWrite), ZipArchiveMode.Update))
                    {
                        foreach (var e in ds)
                        {
                            if (!Ten(e).StartsWith(b.tu, StringComparison.OrdinalIgnoreCase)) continue;
                            string ten = b.trong_zip + Ten(e).Substring(b.tu.Length);
                            foreach (var cu in dz.Entries.Where(x => Ten(x).Equals(ten, StringComparison.OrdinalIgnoreCase)).ToList()) cu.Delete();
                            var moi = dz.CreateEntry(ten, CompressionLevel.Optimal);
                            using (var s = e.Open()) using (var o = moi.Open()) s.CopyTo(o);
                            n++;
                        }
                    }
                    DanhDau(t); Kho.LuuBanGhi(r);
                }
                else throw new Exception("Catalog sai: không hiểu kiểu cài " + b.kieu);
            }
        }
        if (n == 0) { log("DỪNG: gói không có file nào khớp với cách cài. Hãy báo lỗi cho nhóm."); Go(g.id, log); return false; }
        r.ban = g.ban; Kho.LuuBanGhi(r);
        int sl = r.tep.Count(t => !string.IsNullOrEmpty(t.sao_luu));
        log("Đã cài " + n + " file Việt hóa, sao lưu " + sl + " file gốc của game.");
        if (r.tep.Any(t => t.trung)) log("Lưu ý: " + r.tep.Count(t => t.trung) + " file đã là bản Việt hóa từ trước (cài tay), không có bản gốc để trả lại khi gỡ.");
        return true;
    }

    // Go: tra file goc, xoa file Viet hoa. File nao game da cap nhat (khac luc cai) thi de nguyen.
    public static bool Go(string id, Action<string> log)
    {
        var r = Kho.DocBanGhi(id);
        if (r == null) { log("Chưa cài Việt hóa bằng launcher này, không có gì để gỡ."); return true; }
        int tra = 0, xoa = 0, giu = 0, khongGoc = 0;
        for (int i = r.tep.Count - 1; i >= 0; i--)
        {
            var t = r.tep[i];
            try
            {
                bool co = File.Exists(t.dich), khop = co && Khop(t);
                if (co && !khop) { giu++; continue; }
                if (!string.IsNullOrEmpty(t.sao_luu) && File.Exists(t.sao_luu))
                {
                    if (co) File.SetAttributes(t.dich, FileAttributes.Normal);
                    Directory.CreateDirectory(Path.GetDirectoryName(t.dich));
                    File.Copy(t.sao_luu, t.dich, true); tra++;
                }
                else if (t.moi) { if (co) { File.SetAttributes(t.dich, FileAttributes.Normal); File.Delete(t.dich); xoa++; } }
                else if (t.trung) khongGoc++;
            }
            catch (Exception e) { log("  không xử lý được " + t.dich + ": " + e.Message); return false; }
        }
        XoaThuMucRong(r.thu_muc_tao);
        try { Directory.Delete(Kho.SaoLuu(id), true); } catch { }
        Kho.XoaBanGhi(id);
        log("Đã trả " + tra + " file gốc, xóa " + xoa + " file Việt hóa.");
        if (giu > 0) log(giu + " file đã được game cập nhật sau khi cài, giữ nguyên bản mới của game.");
        if (khongGoc > 0) log(khongGoc + " file không có bản gốc (đã cài tay từ trước). Muốn về hẳn bản gốc: Steam > Properties > Installed Files > Verify integrity.");
        return true;
    }

    static void XoaThuMucRong(List<string> ds)
    {
        foreach (var d in ds.OrderByDescending(x => x.Length))
        {
            try { if (Directory.Exists(d) && !Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d); } catch { }
        }
    }

    // ---- don Viet hoa mo coi: game da bi xoa khoi may nhung file Viet hoa / ban sao luu van con
    public static List<BanGhi> DanhSachMoCoi(Catalog cat)
    {
        return Kho.MoiBanGhi().Where(r => !TimGame.HopLe(r.dau_hieu, r.thu_muc)).ToList();
    }

    public static long DungLuongMoCoi(List<BanGhi> ds)
    {
        long b = 0;
        foreach (var r in ds)
        {
            b += Kho.DungLuong(Path.Combine(Kho.Goc, "sao_luu", r.id));
            foreach (var t in r.tep) try { if (File.Exists(t.dich)) b += new FileInfo(t.dich).Length; } catch { }
        }
        return b;
    }

    // goi zip da tai cua game khong con cai
    public static List<string> GoiThua(Catalog cat)
    {
        var dangCai = new HashSet<string>(Kho.MoiBanGhi().Where(r => TimGame.HopLe(r.dau_hieu, r.thu_muc)).Select(r => r.id));
        var kq = new List<string>();
        string tai = Path.Combine(Kho.Goc, "tai");
        if (!Directory.Exists(tai)) return kq;
        foreach (var d in Directory.GetDirectories(tai)) if (!dangCai.Contains(Path.GetFileName(d))) kq.Add(d);
        return kq;
    }

    public static bool Don(List<BanGhi> ds, bool xoaGoiThua, Catalog cat, Action<string> log)
    {
        long giaiPhong = 0;
        foreach (var r in ds)
        {
            int n = 0;
            foreach (var t in r.tep)
            {
                try
                {
                    if (t.trung || !File.Exists(t.dich)) continue;   // file co san tu truoc (cai tay), khong phai launcher tao
                    var fi = new FileInfo(t.dich);
                    if (fi.Length != t.size) continue;   // khong phai file cua minh
                    giaiPhong += fi.Length; File.SetAttributes(t.dich, FileAttributes.Normal); File.Delete(t.dich); n++;
                }
                catch { }
            }
            XoaThuMucRong(r.thu_muc_tao);
            XoaCayRong(r.thu_muc);
            string sl = Path.Combine(Kho.Goc, "sao_luu", r.id);
            giaiPhong += Kho.DungLuong(sl);
            try { if (Directory.Exists(sl)) Directory.Delete(sl, true); } catch { }
            Kho.XoaBanGhi(r.id);
            log("Đã dọn " + r.ten + ": xóa " + n + " file Việt hóa sót lại và bản sao lưu.");
        }
        if (xoaGoiThua)
            foreach (var d in GoiThua(cat)) { giaiPhong += Kho.DungLuong(d); try { Directory.Delete(d, true); } catch { } }
        log("Giải phóng " + Kho.MB(giaiPhong) + ".");
        return true;
    }

    // xoa cac thu muc rong con lai trong thu muc game cu (Steam go game thuong de lai thu muc chua file la)
    static void XoaCayRong(string dir)
    {
        try
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            foreach (var d in Directory.GetDirectories(dir)) XoaCayRong(d);
            if (!Directory.EnumerateFileSystemEntries(dir).Any()) Directory.Delete(dir);
        }
        catch { }
    }
}

