# Dung launcher Xom Tro Viet Hoa thanh 1 file exe.
# Chay: python -I build.py            (ban thu: chep kho\catalog.json canh exe)
#       python -I build.py --phathanh (khong chep catalog: launcher doc CATALOG_URL tren mang)
#       Anh (logo.png, icon.ico, qr.png) lay san trong thu muc anh\.
#       Muon tao lai anh tu file goc: tao file duong_dan_anh.json {"logo": "...png", "qr": "...png"} (can Pillow).
import json, os, shutil, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = [os.path.join(HERE, "src", n) for n in ("XomTroLauncher.cs", "GiaoDien.cs")]
ANH = os.path.join(HERE, "anh")
OUT = os.path.join(HERE, "out")
FW = r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
CSC = os.path.join(FW, "csc.exe")
DUONG_DAN_ANH = os.path.join(HERE, "duong_dan_anh.json")
TEN_EXE = "XomTroVietHoa.exe"

def anh():
    if not os.path.exists(DUONG_DAN_ANH):
        for n in ("logo.png", "icon.ico", "qr.png"):
            if not os.path.exists(os.path.join(ANH, n)): sys.exit("THIEU anh\\" + n)
        return
    from PIL import Image
    with open(DUONG_DAN_ANH, encoding="utf-8") as f: goc = json.load(f)
    LOGO_GOC, QR = goc["logo"], goc["qr"]
    os.makedirs(ANH, exist_ok=True)
    im = Image.open(LOGO_GOC).convert("RGBA")
    im.resize((128, 128), Image.NEAREST).save(os.path.join(ANH, "logo.png"))
    im.save(os.path.join(ANH, "icon.ico"), sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)])
    q = Image.open(QR).convert("RGB")
    if q.width > 700: q = q.resize((700, round(q.height * 700 / q.width)), Image.LANCZOS)
    q.save(os.path.join(ANH, "qr.png"))

def main():
    phat = "--phathanh" in sys.argv
    anh()
    os.makedirs(OUT, exist_ok=True)
    exe = os.path.join(OUT, TEN_EXE)
    cmd = [CSC, "/nologo", "/target:winexe", "/platform:anycpu", "/optimize+", "/codepage:65001", "/out:" + exe,
           "/r:System.dll", "/r:System.Core.dll", "/r:System.Drawing.dll", "/r:System.Windows.Forms.dll",
           "/r:" + os.path.join(FW, "System.IO.Compression.dll"), "/r:System.Web.Extensions.dll",
           "/win32icon:" + os.path.join(ANH, "icon.ico"),
           "/win32manifest:" + os.path.join(HERE, "src", "app.manifest"),
           "/resource:%s,logo.png" % os.path.join(ANH, "logo.png"),
           "/resource:%s,qr.png" % os.path.join(ANH, "qr.png")] + SRC
    r = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    print(r.stdout.strip()); print(r.stderr.strip())
    if r.returncode != 0: sys.exit("BIEN DICH LOI")
    cat = os.path.join(OUT, "catalog.json")
    if phat:
        if os.path.exists(cat): os.remove(cat)
    else:
        shutil.copy(os.path.join(HERE, "kho", "catalog.json"), cat)
    print("exe: %s (%.1f MB)%s" % (exe, os.path.getsize(exe) / 1e6, "" if phat else " + catalog.json (ban thu)"))

if __name__ == "__main__":
    main()
