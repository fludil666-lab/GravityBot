using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// GravityBot: вся игра создаётся из этого одного скрипта (сцену настраивать не нужно).
// Положи файл в Assets/Scripts и нажми Play. Управление: A/D, Space, F, R, Esc.
public class GravityBot : MonoBehaviour
{
    const int W = 24, H = 13, SR = 22050;
    const float T = 40f;
    static readonly string[] DSL = {
        "Первый шаг|p2,11|R12,4,12,11,#|E21,11|s5,5,F — переключить гравитацию|s16,5,Стена? Иди по потолку",
        "Ящик на кнопку|p2,11|b4,11|R18,1,18,11,D|T10,1|E21,11|R7,8,9,8,#|R12,6,14,6,#|s7,5,Эксперимент провалился, модуль нестабилен|s12,3,F — гравитация. Ящик на кнопку у потолка",
        "Ступенька|p2,11|b8,11|R14,9,22,11,#|E20,8|s6,5,Ящик — как ступенька|s6,6,Подвинь его к уступу и залезь|s19,6,Выход",
        "Две комнаты|p2,11|b15,11|R6,4,6,11,#|R12,0,12,8,#|R21,1,21,11,D|T20,1|E22,11|R8,11,10,11,x|s3,6,Стена? Иди по потолку|s17,4,Используй ящик, чтобы нажать кнопку",
        "Шипы|p2,11|R6,11,15,11,x|E21,11|s10,5,Красное — смертельно. Иди по потолку",
        "Зигзаг|p2,11|R5,11,7,11,x|R11,1,13,1,x|R17,11,19,11,x|E22,11|s12,6,Шипы то снизу, то сверху",
        "Комбинация|p2,11|b10,11|b18,11|R3,11,6,11,x|R8,4,8,11,#|R16,0,16,7,#|R16,8,16,11,D|T13,11|t20,1|R21,1,21,11,d|E22,11|s3,3,Выход рядом, но гравитация обманчива|s12,4,Ящик на кнопку — дверь откроется|s18.7,5,Выход за дверью",
        "Слалом|p2,11|R6,5,6,11,#|R10,1,10,7,#|R14,5,14,11,#|R18,1,18,7,#|R11,11,13,11,x|R15,1,17,1,x|E22,11|s3,3,Вверх, вниз, вверх, вниз",
        "Два замка|p2,11|b4,11|b14,11|R12,1,12,11,D|T9,1|R21,1,21,11,d|t20,1|R15,11,17,11,x|E22,11|s6,5,Два замка — два ящика|s17,5,Не спеши опускаться",
        "Точный бросок|p2,11|b10,11|R8,4,8,11,#|R11,11,13,11,x|T16,11|R20,1,20,11,D|E22,11|s4,3,Брось ящик точно на кнопку",
        "Двойной замок|p1,11|b10,11|b18,11|R3,11,6,11,x|R8,4,8,11,#|T13,11|R16,0,16,7,#|R16,8,16,11,D|t19,1|R20,11,20,11,x|R21,1,21,11,d|E22,11|s4,3,Всё сразу",
        "Длинная дорога|p1,11|b8,11|b17,11|R2,11,5,11,x|R6,4,6,11,#|R9,11,11,11,x|T13,11|R14,1,14,11,D|t19,1|R20,11,20,11,x|R21,1,21,11,d|E22,11|s9,4,Точность",
        "Всё наверху|p1,11|b3,11|R5,11,20,11,x|T19,1|R21,1,21,11,D|E22,1|s7,5,Всё происходит на потолке|s14,3,Перепрыгни ящик по потолку",
        "Две кнопки подряд|p2,11|b4,11|b13,11|R5,11,7,11,x|T9,1|R11,1,11,11,D|R14,11,16,11,x|t19,1|R21,1,21,11,d|E22,11|s3,4,Первый ящик|s16,5,Второй ящик",
        "Колодцы|p2,11|R5,1,6,7,#|R11,5,12,11,#|R16,1,17,7,#|R8,11,10,11,x|R13,1,15,1,x|R19,11,20,11,x|E22,1|s2,5,Вверх — вниз — вверх",
        "Острова|p2,8|R1,9,4,11,#|R10,9,13,11,#|R19,9,22,11,#|R5,11,9,11,x|R14,11,18,11,x|E21,8|s2,5,Острова|s14,5,Лети через пропасти",
        "Бросок через пропасть|p2,11|b9,11|R6,4,6,11,#|R11,11,15,11,x|T17,11|R19,1,19,11,D|E22,11|s3,3,Бросок через пропасть",
        "Три комнаты|p1,11|b8,11|b16,11|R2,11,5,11,x|R6,4,6,11,#|R9,11,11,11,x|T13,11|R14,1,14,11,D|R15,11,17,11,x|t19,1|R21,1,21,11,d|E22,11|s9,4,Не спеши|s17,5,Потолок — твой друг",
        "Две ступеньки|p2,11|b8,11|b13,8|R11,9,16,11,#|R17,6,22,11,#|E21,5|s3,6,Две ступеньки|s3,7,Подвинь ящики к уступам",
        "Финал|p1,11|b3,11|b14,11|R4,11,11,11,x|T9,1|R12,1,12,11,D|R15,11,18,11,x|t20,1|R21,1,21,11,d|E22,11|s5,5,Всё держится на потолке|s16,5,Точность"
    };

    class Body { public float x, y, w, h, vy; public Transform tr; }
    class Txt { public float x, y; public string s; }
    enum St { Title, Menu, Levels, Settings, Play, Card, End }

    St state = St.Title; bool paused, jp, fp, onG, latT, latt, musicOn = true;
    int lvl, flips, fc, saveL = -1, saveM;
    float G = 1, face = 1, playTime, mv = .6f, sv = .7f;
    char[,] a = new char[H, W];
    Body P; readonly List<Body> boxes = new List<Body>(); readonly List<Txt> texts = new List<Txt>();
    readonly List<SpriteRenderer> doorD = new List<SpriteRenderer>(), doord = new List<SpriteRenderer>(), plT = new List<SpriteRenderer>(), plt = new List<SpriteRenderer>();
    Transform root, eye; Sprite sq, circ, tri; Camera cam;
    AudioSource music, sfx; AudioClip cJump, cFlip, cBtn, cWin;
    Sprite glow, grad; Transform bgRoot, partRoot, menuRoot, menuBot; SpriteRenderer gradR; float gradS = -1, flash, t60, saveT; GUIStyle bs, ps;
    readonly List<SpriteRenderer> exits = new List<SpriteRenderer>(), glT = new List<SpriteRenderer>(), glt = new List<SpriteRenderer>();
    readonly List<Transform> stars = new List<Transform>(), plats = new List<Transform>();
    class Part { public Transform tr; public SpriteRenderer r; public Vector2 v; public float l; }
    readonly List<Part> parts = new List<Part>();
    bool IsMenu() { return state == St.Title || state == St.Menu || state == St.Levels || state == St.Settings; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { if (GameObject.Find("GravityBot") == null) new GameObject("GravityBot").AddComponent<GravityBot>(); }

    void Awake()
    {
        Application.targetFrameRate = 60; Time.fixedDeltaTime = 1f / 60f;
        saveL = PlayerPrefs.GetInt("gb_l", -1); saveM = PlayerPrefs.GetInt("gb_m", 0);
        mv = PlayerPrefs.GetFloat("gb_mv", .6f); sv = PlayerPrefs.GetFloat("gb_sv", .7f); musicOn = PlayerPrefs.GetInt("gb_on", 1) == 1;
        cam = Camera.main;
        if (cam == null) { var go = new GameObject("Camera"); go.tag = "MainCamera"; cam = go.AddComponent<Camera>(); }
        cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(10, 14, 28, 255);
        cam.transform.position = new Vector3(12, 6.5f, -10);
        sq = MakeSprite(4, (x, y) => true);
        circ = MakeSprite(32, (x, y) => (x - 15.5f) * (x - 15.5f) + (y - 15.5f) * (y - 15.5f) <= 256f);
        tri = MakeSprite(32, (x, y) => Mathf.Abs(x - 15.5f) <= (31 - y) * .5f + .01f);
        MakeBackground(); var mgo = new GameObject("Music"); mgo.transform.SetParent(transform); music = mgo.AddComponent<AudioSource>(); mgo.AddComponent<AudioLowPassFilter>().cutoffFrequency = 1600f; music.loop = true; music.clip = MakeMusic(); music.Play();
        sfx = gameObject.AddComponent<AudioSource>();
        cJump = Clip(.2f, b => Tone(b, 0, 260, 560, .15f, 0, .4f));
        cFlip = Clip(.3f, b => { Tone(b, 0, 160, 720, .22f, 2, .25f); Tone(b, .05f, 700, 300, .15f, 0, .2f); });
        cBtn = Clip(.4f, b => { Tone(b, 0, 520, 520, .12f, 1, .2f); Tone(b, .1f, 780, 780, .25f, 1, .2f); });
        cWin = Clip(.9f, b => { float[] f = { 523, 659, 784, 1047 }; for (int i = 0; i < 4; i++) Tone(b, i * .12f, f[i], f[i], .3f, 3, .4f); });
        Build(0);
    }

    // ---------- фон, свечение, частицы ----------
    Sprite MakeAlpha(int n, System.Func<int, int, float> f)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false); var px = new Color[n * n];
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) px[y * n + x] = new Color(1, 1, 1, f(x, y));
        t.SetPixels(px); t.Apply(); return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
    }
    Transform BuildBot(Transform pt)
    {
        Color cy = new Color(.15f, .83f, 1f);
        Spr(glow, pt, Vector2.zero, Vector2.one * 2.4f, new Color(.15f, .83f, 1f, .35f), 9);
        Spr(sq, pt, new Vector2(0, -.19f), new Vector2(.6f, .52f), Color.white, 10); Spr(sq, pt, new Vector2(0, -.19f), new Vector2(.54f, .46f), cy, 11);
        Spr(circ, pt, new Vector2(0, .2f), new Vector2(.54f, .54f), Color.white, 10); Spr(circ, pt, new Vector2(0, .2f), new Vector2(.48f, .48f), cy, 11);
        var e = new GameObject("Eye").transform; e.SetParent(pt, false); e.localPosition = new Vector3(0, .22f, 0);
        Spr(sq, e, Vector2.zero, new Vector2(.32f, .14f), new Color(.02f, .13f, .17f), 12);
        Spr(sq, e, new Vector2(-.07f, 0), new Vector2(.075f, .075f), Color.white, 13); Spr(sq, e, new Vector2(.09f, 0), new Vector2(.075f, .075f), Color.white, 13);
        Spr(sq, pt, new Vector2(-.15f, .52f), new Vector2(.04f, .18f), cy, 10); Spr(sq, pt, new Vector2(.15f, .52f), new Vector2(.04f, .18f), cy, 10);
        return e;
    }
    void MakeBackground()
    {
        glow = MakeAlpha(64, (x, y) => { float d = Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f)) / 31.5f; return Mathf.Pow(Mathf.Clamp01(1 - d), 2); });
        grad = MakeAlpha(64, (x, y) => y / 63f);
        bgRoot = new GameObject("BG").transform; partRoot = new GameObject("Parts").transform; menuRoot = new GameObject("MenuScene").transform;
        Spr(sq, bgRoot, new Vector2(12, 6.5f), new Vector2(30, 16), new Color32(10, 20, 40, 255), -20);
        gradR = Spr(grad, bgRoot, new Vector2(12, 6.5f), new Vector2(30, 13), new Color32(29, 16, 54, 255), -19);
        for (int i = 0; i < 45; i++) stars.Add(Spr(sq, bgRoot, Vector2.zero, Vector2.one * .05f, new Color(.7f, .86f, 1f, .3f), -18).transform);
        Color gl = new Color(.15f, .83f, 1f, .05f);
        for (int x = 0; x <= W; x++) Spr(sq, bgRoot, new Vector2(x, 6.5f), new Vector2(.02f, 13), gl, -17);
        for (int y = 0; y <= H; y++) Spr(sq, bgRoot, new Vector2(12, y), new Vector2(24, .02f), gl, -17);
        for (int i = 0; i < 7; i++)
        {
            float w = (90 + i * 12) / T; var tr = new GameObject("P").transform; tr.SetParent(menuRoot, false); plats.Add(tr);
            Spr(sq, tr, Vector2.zero, new Vector2(w, .35f), new Color32(35, 42, 58, 255), -3); Spr(sq, tr, new Vector2(0, .16f), new Vector2(w, .05f), new Color(.15f, .83f, 1f, .5f), -2);
        }
        Color wall = new Color32(42, 49, 64, 255), edge = new Color(.15f, .83f, 1f);
        Spr(sq, menuRoot, new Vector2(12, 12.5f), new Vector2(24, 1), wall, 0); Spr(sq, menuRoot, new Vector2(12, .5f), new Vector2(24, 1), wall, 0);
        Spr(sq, menuRoot, new Vector2(12, 11.95f), new Vector2(24, .05f), edge, 1); Spr(sq, menuRoot, new Vector2(12, 1.05f), new Vector2(24, .05f), edge, 1);
        menuBot = new GameObject("MBot").transform; menuBot.SetParent(menuRoot, false); BuildBot(menuBot);
        menuRoot.gameObject.SetActive(false);
    }
    void Burst(float px, float py, Color c)
    {
        for (int i = 0; i < 16; i++)
        {
            var r = Spr(sq, partRoot, WP(px, py), Vector2.one * .09f, c, 20); float an = i * .39f;
            parts.Add(new Part { tr = r.transform, r = r, l = .5f, v = new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * (1f + Random.value * 2.5f) });
        }
    }

    // ---------- спрайты, звук ----------
    Sprite MakeSprite(int n, System.Func<int, int, bool> f)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false); var px = new Color32[n * n];
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) px[y * n + x] = f(x, y) ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
        t.SetPixels32(px); t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
    }
    SpriteRenderer Spr(Sprite s, Transform par, Vector2 pos, Vector2 size, Color c, int order)
    {
        var go = new GameObject("s"); go.transform.SetParent(par, false);
        go.transform.localPosition = pos; go.transform.localScale = new Vector3(size.x, size.y, 1);
        var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.color = c; r.sortingOrder = order; return r;
    }
    static float Fr(float s) { return 110f * Mathf.Pow(2f, s / 12f); }
    AudioClip Clip(float len, System.Action<float[]> fill) { var b = new float[(int)(len * SR)]; fill(b); return MakeClip(b); }
    AudioClip MakeClip(float[] b)
    {
        for (int i = 0; i < b.Length; i++) b[i] = Mathf.Clamp(b[i], -1f, 1f);
        var c = AudioClip.Create("c", b.Length, 1, SR, false); c.SetData(b, 0); return c;
    }
    void Tone(float[] b, float at, float f1, float f2, float dur, int ty, float vol, float dec = 4f)
    {
        int s0 = (int)(at * SR), n = (int)(dur * SR); float ph = 0;
        for (int i = 0; i < n && s0 + i < b.Length; i++)
        {
            float t = (float)i / n, f = f1 * Mathf.Pow(f2 / f1, t); ph += f / SR; float p = ph - Mathf.Floor(ph);
            float w = ty == 0 ? Mathf.Sin(p * 6.2832f) : ty == 1 ? (p < .5f ? 1f : -1f) : ty == 2 ? 2 * p - 1 : 1 - 4 * Mathf.Abs(p - .5f);
            b[s0 + i] += w * vol * Mathf.Exp(-dec * t) * Mathf.Min(1f, i / 200f);
        }
    }
    AudioClip MakeMusic()
    {
        var rnd = new System.Random(7); int[] pr = { 0, -4, 3, -2 }, sc = { 0, 3, 5, 7, 10, 12, 15, 17 }; float step = .23f;
        var buf = new float[(int)(64 * step * SR)];
        for (int st = 0; st < 64; st++)
        {
            int r = pr[st / 16], k = st % 16; float at = st * step;
            if (k % 4 == 0) Tone(buf, at, Fr(r - 12), Fr(r - 12), .5f, 0, .5f);
            if (k == 0) foreach (int i in new[] { 0, 7, 12 }) Tone(buf, at, Fr(r + i), Fr(r + i), 3.2f, 3, .12f, 1f);
            if (k % 2 == 0 || rnd.NextDouble() < .25) { int n = sc[rnd.Next(sc.Length)]; Tone(buf, at, Fr(r + n + 12), Fr(r + n + 12), .4f, 1, .05f); }
        }
        return MakeClip(buf);
    }
    void Sfx(AudioClip c) { sfx.PlayOneShot(c, sv); }

    // ---------- уровень ----------
    static int I(string s) { return int.Parse(s, CultureInfo.InvariantCulture); }
    static float F(string s) { return float.Parse(s, CultureInfo.InvariantCulture); }
    static Vector3 WP(float px, float py) { return new Vector3(px / T, H - py / T, 0); }

    void Build(int n)
    {
        lvl = n; if (root) Destroy(root.gameObject);
        root = new GameObject("Level").transform;
        doorD.Clear(); doord.Clear(); exits.Clear(); glT.Clear(); glt.Clear(); plT.Clear(); plt.Clear(); boxes.Clear(); texts.Clear();
        latT = latt = false; G = 1; fc = 0;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) a[y, x] = (x == 0 || y == 0 || x == W - 1 || y == H - 1) ? '#' : '.';
        int px = 2, py = 11; var bl = new List<int[]>(); var q = DSL[n].Split('|');
        for (int i = 1; i < q.Length; i++)
        {
            char c = q[i][0]; var v = q[i].Substring(1).Split(',');
            if (c == 'p') { px = I(v[0]); py = I(v[1]); }
            else if (c == 'b') bl.Add(new[] { I(v[0]), I(v[1]) });
            else if (c == 's') texts.Add(new Txt { x = F(v[0]), y = F(v[1]), s = string.Join(",", v, 2, v.Length - 2) });
            else if (c == 'R') { char ch = v[4][0]; for (int y = I(v[1]); y <= I(v[3]); y++) for (int x = I(v[0]); x <= I(v[2]); x++) a[y, x] = ch; }
            else a[I(v[1]), I(v[0])] = c;
        }
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            char c = a[y, x]; Vector2 p = WP(x * T + 20, y * T + 20);
            if (c == '#') { Spr(sq, root, p, Vector2.one, new Color32(61, 71, 92, 255), 0); Spr(sq, root, p, Vector2.one * .93f, new Color32(42, 49, 64, 255), 1); }
            else if (c == 'D' || c == 'd') { for (int i = 0; i < 4; i++) (c == 'D' ? doorD : doord).Add(Spr(sq, root, new Vector2(p.x, p.y + .375f - i * .25f), new Vector2(.8f, .1f), Color.red, 4)); }
            
            else if (c == 'T' || c == 't') { var r = Spr(sq, root, new Vector2(p.x, y < 6 ? p.y + .5f - .09f : p.y - .5f + .09f), new Vector2(.8f, .18f), Color.red, 4); (c == 'T' ? plT : plt).Add(r); (c == 'T' ? glT : glt).Add(Spr(glow, root, r.transform.localPosition, Vector2.one * 1.5f, Color.red, 3)); }
            else if (c == 'E')
            {
                Color ec = new Color(.15f, .83f, 1f); Spr(glow, root, p, Vector2.one * 2.4f, new Color(.15f, .83f, 1f, .4f), 2);
                exits.Add(Spr(sq, root, p, new Vector2(.8f, .95f), new Color(.15f, .83f, 1f, .3f), 3));
                Spr(sq, root, p + new Vector2(0, .475f), new Vector2(.8f, .04f), ec, 4); Spr(sq, root, p - new Vector2(0, .475f), new Vector2(.8f, .04f), ec, 4);
                Spr(sq, root, p + new Vector2(.4f, 0), new Vector2(.04f, .95f), ec, 4); Spr(sq, root, p - new Vector2(.4f, 0), new Vector2(.04f, .95f), ec, 4);
            }
            else if (c == 'x') { Spr(glow, root, p, Vector2.one * 1.7f, new Color(1f, .2f, .3f, .3f), 2); bool up = y >= 6; for (int i = 0; i < 3; i++) Spr(tri, root, new Vector2(p.x - .333f + i * .333f, up ? p.y - .2f : p.y + .2f), new Vector2(.333f, up ? .6f : -.6f), new Color(1f, .23f, .36f), 5); }
        }
        foreach (var bp in bl)
        {
            var b = new Body { x = bp[0] * T + 3, y = (bp[1] + 1) * T - 34, w = 34, h = 34 };
            var t = new GameObject("Box").transform; t.SetParent(root, false); b.tr = t;
            Spr(glow, t, Vector2.zero, Vector2.one * 2f, new Color(1f, .69f, .18f, .3f), 7); Spr(sq, t, Vector2.zero, Vector2.one * .88f, new Color(1f, .95f, .8f), 8); Spr(sq, t, Vector2.zero, Vector2.one * .76f, new Color(1f, .69f, .18f), 9);
            Spr(sq, t, Vector2.zero, new Vector2(.06f, .85f), new Color(.54f, .35f, 0f), 10).transform.localRotation = Quaternion.Euler(0, 0, 45);
            Spr(sq, t, Vector2.zero, new Vector2(.06f, .85f), new Color(.54f, .35f, 0f), 10).transform.localRotation = Quaternion.Euler(0, 0, -45);
            boxes.Add(b);
        }
        P = new Body { x = px * T + 7, y = (py + 1) * T - 34, w = 26, h = 34 };
        var pt = new GameObject("Player").transform; pt.SetParent(root, false); P.tr = pt;
        eye = BuildBot(pt);
    }
    void StartLevel(int n, bool fresh) { if (fresh) { playTime = 0; flips = 0; } Build(n); state = St.Play; paused = false; if (n > 0) saveT = 2.5f; }

    // ---------- физика (порт из браузерной версии) ----------
    bool Sol(int x, int y)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return true;
        char c = a[y, x]; return c == '#' || (c == 'D' && !latT) || (c == 'd' && !latt);
    }
    bool HitT(Body b)
    {
        int x0 = Mathf.FloorToInt(b.x / T), x1 = Mathf.FloorToInt((b.x + b.w - .01f) / T), y0 = Mathf.FloorToInt(b.y / T), y1 = Mathf.FloorToInt((b.y + b.h - .01f) / T);
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) if (Sol(x, y)) return true;
        return false;
    }
    static bool Ov(Body p, Body q) { return p.x < q.x + q.w && p.x + p.w > q.x && p.y < q.y + q.h && p.y + p.h > q.y; }
    // mode 0 игрок, 1 падающий ящик, 2 ящик, который толкает игрок
    bool Step(Body b, bool ax, float s, int mode)
    {
        int n = Mathf.CeilToInt(Mathf.Abs(s)); if (n == 0) return true; float d = s / n;
        for (int i = 0; i < n; i++)
        {
            if (ax) b.x += d; else b.y += d;
            bool bad = HitT(b);
            if (!bad)
            {
                var os = new List<Body>(boxes); if (mode == 1) os.Add(P);
                foreach (var o in os)
                {
                    if (o == b || !Ov(b, o)) continue;
                    if (mode == 0 && ax) { if (!Step(o, true, d, 2)) { bad = true; break; } } else { bad = true; break; }
                }
            }
            if (bad) { if (ax) b.x -= d; else b.y -= d; return false; }
        }
        return true;
    }

    void Update()
    {
        music.volume = musicOn ? mv * .5f : 0f;
        float dt = Time.deltaTime; flash = Mathf.Max(0f, flash - dt * 3.6f); saveT = Mathf.Max(0f, saveT - dt);
        music.pitch = Mathf.Lerp(music.pitch, (state == St.Play && G < 0) ? 1.15f : 1f, .08f);
        for (int i = parts.Count - 1; i >= 0; i--) { var p = parts[i]; p.tr.position += (Vector3)(p.v * dt); p.l -= dt; var pc = p.r.color; pc.a = Mathf.Max(0f, p.l / .5f); p.r.color = pc; if (p.l <= 0) { Destroy(p.tr.gameObject); parts.RemoveAt(i); } }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) jp = true;
        if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.DownArrow)) fp = true;
        if (state == St.Play)
        {
            if (Input.GetKeyDown(KeyCode.R)) Build(lvl);
            if (Input.GetKeyDown(KeyCode.Escape)) { state = St.Menu; paused = true; }
        }
    }

    void FixedUpdate()
    {
        if (state != St.Play) return;
        playTime += Time.fixedDeltaTime; fc--;
        float L = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        if (L != 0) face = L;
        if (fp && fc <= 0) { G = -G; fc = 12; flips++; Sfx(cFlip); flash = 1f; Burst(P.x + 13, P.y + 17, new Color(.15f, .83f, 1f)); }
        fp = false;
        if (jp && onG) { P.vy = -G * 11f; onG = false; Sfx(cJump); }
        jp = false;
        P.vy = Mathf.Clamp(P.vy + G * .55f, -12f, 12f);
        Step(P, true, L * 3.3f, 0); onG = false;
        if (!Step(P, false, P.vy, 0)) { if (P.vy * G > 0) onG = true; P.vy = 0; }
        foreach (var o in boxes) { o.vy = Mathf.Clamp(o.vy + G * .55f, -12f, 12f); if (!Step(o, false, o.vy, 1)) o.vy = 0; }
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            char c = a[y, x];
            if ((c == 'T' && !latT) || (c == 't' && !latt))
                foreach (var o in boxes)
                {
                    float cx = o.x + 17, cy = o.y + 17;
                    if (cx > x * T && cx < x * T + T && cy > y * T && cy < y * T + T) { if (c == 'T') latT = true; else latt = true; Sfx(cBtn); Burst(x * T + 20, y * T + 20, new Color(.24f, 1f, .56f)); }
                }
            if (c == 'E' && P.x + 13 > x * T && P.x + 13 < x * T + T && P.y + 17 > y * T && P.y + 17 < y * T + T) { Win(); return; }
        }
        float[] qx = { P.x + 6, P.x + 20 }, qy = { P.y + 6, P.y + 28 };
        foreach (float ix in qx) foreach (float iy in qy)
            if (a[Mathf.FloorToInt(iy / T), Mathf.FloorToInt(ix / T)] == 'x') { Sfx(cFlip); Burst(P.x + 13, P.y + 17, new Color(1f, .23f, .36f)); Build(lvl); return; }
    }

    void Win()
    {
        state = St.Card; Sfx(cWin);
        bool last = lvl == DSL.Length - 1;
        saveM = Mathf.Max(saveM, Mathf.Min(lvl + 1, DSL.Length - 1)); saveL = last ? lvl : lvl + 1;
        PlayerPrefs.SetInt("gb_l", saveL); PlayerPrefs.SetInt("gb_m", saveM); PlayerPrefs.Save();
    }

    void LateUpdate()
    {
        cam.orthographicSize = Mathf.Max(6.5f, 12f / cam.aspect);
        t60 = Time.time * 60f; bool menu = IsMenu();
        if (root != null && root.gameObject.activeSelf == menu) root.gameObject.SetActive(!menu);
        menuRoot.gameObject.SetActive(menu);
        float gg = menu ? (Mathf.Floor(t60 / 200f) % 2 == 1 ? -1f : 1f) : G;
        gradS = Mathf.Lerp(gradS, gg > 0 ? -1f : 1f, .1f);
        gradR.transform.localScale = new Vector3(30, 13 * gradS, 1);
        for (int i = 0; i < stars.Count; i++) { stars[i].position = WP((i * 97 + t60 * .05f * (i % 3 + 1)) % 960f, (i * 61) % 520); stars[i].GetComponent<SpriteRenderer>().color = new Color(.7f, .86f, 1f, .15f + .15f * Mathf.Sin(t60 * .03f + i)); }
        if (menu)
        {
            for (int i = 0; i < plats.Count; i++) { float w = 90 + i * 12, x = (i * 170 + t60 * (.3f + i * .12f)) % 1100 - 120, y = 70 + i * 58 + Mathf.Sin(t60 * .02f + i) * 8; plats[i].position = WP(x + w / 2, y + 7); }
            float c = Mathf.Floor(t60 / 200f), k = Mathf.Min(1f, (t60 % 200f) / 30f), e = k * k * (3 - 2 * k); bool up = c % 2 == 1;
            menuBot.position = WP((t60 * 1.6f) % 1040 - 40, up ? 463 + (57 - 463) * e : 57 + (463 - 57) * e);
            menuBot.localScale = new Vector3(1, up ? -1 : 1, 1);
            return;
        }
        if (P == null) return;
        P.tr.position = WP(P.x + 13, P.y + 17); P.tr.localScale = new Vector3(1, G > 0 ? 1 : -1, 1);
        eye.localPosition = new Vector3(face * .05f, .22f, 0);
        foreach (var b in boxes) b.tr.position = WP(b.x + 17, b.y + 17);
        Color open = new Color(.24f, 1f, .56f, .2f), shut = new Color(1f, .35f, .3f, 1f), on = new Color(.24f, 1f, .56f), off = new Color(.55f, .18f, .18f);
        foreach (var r in doorD) r.color = latT ? open : shut;
        foreach (var r in doord) r.color = latt ? open : shut;
        foreach (var r in plT) r.color = latT ? on : off;
        foreach (var r in plt) r.color = latt ? on : off;
        foreach (var r in glT) r.color = latT ? new Color(.24f, 1f, .56f, .5f) : new Color(1f, .2f, .2f, .12f);
        foreach (var r in glt) r.color = latt ? new Color(.24f, 1f, .56f, .5f) : new Color(1f, .2f, .2f, .12f);
        foreach (var r in exits) r.color = new Color(.15f, .83f, 1f, .25f + .15f * Mathf.Sin(t60 * .08f));
    }

    // ---------- интерфейс (IMGUI) ----------
    void Lbl(string t, float x, float y, float w, float h, int size, Color c)
    {
        var st = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        st.normal.textColor = new Color(c.r, c.g, c.b, .22f); float o = Mathf.Max(1.5f, size * .04f);
        GUI.Label(new Rect(x - o, y, w, h), t, st); GUI.Label(new Rect(x + o, y, w, h), t, st); GUI.Label(new Rect(x, y - o, w, h), t, st); GUI.Label(new Rect(x, y + o, w, h), t, st);
        st.normal.textColor = c; GUI.Label(new Rect(x, y, w, h), t, st);
    }
    bool Btn(float cx, float y, string t, bool on = true, float w = 280)
    {
        if (bs == null)
        {
            bs = new GUIStyle(GUI.skin.button) { fontSize = 18, fontStyle = FontStyle.Bold, border = new RectOffset(2, 2, 2, 2) };
            bs.normal.background = BtnTex(false); bs.hover.background = BtnTex(true); bs.active.background = BtnTex(true);
            bs.normal.textColor = Color.white; bs.hover.textColor = new Color(.02f, .1f, .14f); bs.active.textColor = bs.hover.textColor;
        }
        GUI.enabled = on; bool r = GUI.Button(new Rect(cx - w / 2, y, w, 42), t, bs); GUI.enabled = true; return r;
    }
    Texture2D BtnTex(bool fill)
    {
        var t = new Texture2D(12, 12, TextureFormat.RGBA32, false); Color cy = new Color(.15f, .83f, 1f);
        for (int y = 0; y < 12; y++) for (int x = 0; x < 12; x++) t.SetPixel(x, y, (x < 2 || y < 2 || x > 9 || y > 9 || fill) ? cy : new Color(.05f, .12f, .2f, .92f));
        t.Apply(); return t;
    }
    void Panel(float cx, float y, float w, float h)
    {
        if (ps == null)
        {
            var t = new Texture2D(12, 12, TextureFormat.RGBA32, false);
            for (int j = 0; j < 12; j++) for (int i = 0; i < 12; i++) t.SetPixel(i, j, (i < 2 || j < 2 || i > 9 || j > 9) ? new Color(.15f, .83f, 1f, .5f) : new Color(.03f, .05f, .1f, .93f));
            t.Apply(); ps = new GUIStyle(GUI.skin.box) { border = new RectOffset(2, 2, 2, 2) }; ps.normal.background = t;
        }
        GUI.Box(new Rect(cx - w / 2, y, w, h), GUIContent.none, ps);
    }
    void SavePrefs() { PlayerPrefs.SetFloat("gb_mv", mv); PlayerPrefs.SetFloat("gb_sv", sv); PlayerPrefs.SetInt("gb_on", musicOn ? 1 : 0); PlayerPrefs.Save(); }

    void OnGUI()
    {
        float s = Screen.height / 540f; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        float sw = Screen.width / s, cx = sw / 2; GUI.skin.button.fontSize = 18;
        Color cy = new Color(.15f, .83f, 1f);
        if (state == St.Play || state == St.Card || state == St.End)
        {
            foreach (var t in texts)
            {
                Vector3 sp = cam.WorldToScreenPoint(WP(t.x * T + 20, t.y * T));
                Lbl(t.s, sp.x / s - 300, (Screen.height - sp.y) / s - 12, 600, 24, 14, new Color(.75f, .96f, 1f));
            }
            Lbl("Уровень " + (lvl + 1) + " / " + DSL.Length + " · " + DSL[lvl].Split('|')[0], 10, 4, 400, 26, 15, new Color(.7f, .78f, .9f));
            Lbl("Гравитация: " + (G > 0 ? "ВНИЗ" : "ВВЕРХ"), sw - 260, 4, 250, 26, 16, cy);
            Lbl("A/D — движение · Space — прыжок · F — гравитация · R — рестарт · Esc — меню", 0, 515, sw, 22, 12, new Color(.55f, .62f, .75f));
            if (saveT > 0 && state == St.Play) Lbl("Прогресс сохранён", 10, 42, 300, 22, 13, new Color(.24f, 1f, .56f));
        }
        if (state != St.Play) { GUI.color = new Color(0, 0, 0, IsMenu() ? .25f : .5f); GUI.DrawTexture(new Rect(0, 0, sw, 540), Texture2D.whiteTexture); GUI.color = Color.white; }
        if (flash > 0) { GUI.color = new Color(1, 1, 1, flash * .15f); GUI.DrawTexture(new Rect(0, 0, sw, 540), Texture2D.whiteTexture); GUI.color = Color.white; }
        switch (state)
        {
            case St.Title:
                Lbl("GRAVITYBOT", 0, 130, sw, 90, 72, cy); Lbl("ПЕРЕВЕРНИ МИР · НАЙДИ ВЫХОД", 0, 215, sw, 30, 16, new Color(.62f, .7f, .85f));
                if (Btn(cx, 300, "Начать")) state = St.Menu;
                Lbl("со звуком: музыка включится после нажатия", 0, 350, sw, 20, 11, new Color(.5f, .58f, .72f)); break;
            case St.Menu:
                Lbl("GRAVITYBOT", 0, 60, sw, 70, 56, cy); Lbl("ПЕРЕВЕРНИ МИР · НАЙДИ ВЫХОД", 0, 128, sw, 24, 14, new Color(.62f, .7f, .85f));
                float y = 160;
                if (paused) { if (Btn(cx, y, "Вернуться в игру")) { state = St.Play; paused = false; } }
                else if (Btn(cx, y, saveL >= 0 ? "Продолжить" : "Играть")) StartLevel(saveL >= 0 ? saveL : 0, saveL < 0);
                if (Btn(cx, y + 54, "Новая игра")) StartLevel(0, true);
                if (Btn(cx, y + 108, "Выбор уровня")) state = St.Levels;
                if (Btn(cx, y + 162, "Настройки")) state = St.Settings;
                if (Btn(cx, y + 216, "Выход")) Application.Quit();
                break;
            case St.Levels:
                Panel(cx, 35, 460, 420); Lbl("Выбор уровня", 0, 50, sw, 50, 36, cy);
                for (int i = 0; i < DSL.Length; i++)
                    if (Btn(cx - 160 + (i % 5) * 80, 130 + (i / 5) * 56, (i + 1).ToString(), i <= saveM, 70)) StartLevel(i, i == 0);
                if (Btn(cx, 400, "Назад")) state = St.Menu;
                break;
            case St.Settings:
                Panel(cx, 40, 460, 340); Lbl("Настройки", 0, 60, sw, 50, 36, cy);
                Lbl("Музыка", cx - 200, 150, 100, 30, 16, Color.white); mv = GUI.HorizontalSlider(new Rect(cx - 80, 162, 240, 20), mv, 0, 1);
                Lbl("Звуки", cx - 200, 200, 100, 30, 16, Color.white); sv = GUI.HorizontalSlider(new Rect(cx - 80, 212, 240, 20), sv, 0, 1);
                musicOn = GUI.Toggle(new Rect(cx - 80, 250, 240, 24), musicOn, " Музыка включена");
                if (Btn(cx, 320, "Назад")) { SavePrefs(); state = St.Menu; }
                break;
            case St.Card:
                Panel(cx, 170, 520, 180); Lbl("Уровень " + (lvl + 1) + " пройден!", 0, 190, sw, 60, 40, cy);
                if (Btn(cx, 280, lvl == DSL.Length - 1 ? "Финал" : "Дальше")) { if (lvl == DSL.Length - 1) state = St.End; else StartLevel(lvl + 1, false); }
                break;
            case St.End:
                Panel(cx, 135, 700, 215); Lbl("Все " + DSL.Length + " уровней пройдены!", 0, 150, sw, 60, 40, cy);
                Lbl("Время: " + Mathf.FloorToInt(playTime / 60) + " мин " + Mathf.FloorToInt(playTime % 60) + " с · переключений гравитации: " + flips, 0, 220, sw, 30, 18, Color.white);
                if (Btn(cx, 290, "В меню")) { state = St.Menu; paused = false; }
                break;
        }
    }
}
