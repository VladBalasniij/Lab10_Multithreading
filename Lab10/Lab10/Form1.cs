/*
 * Лабораторна робота №10 — Багатопотоковість .NET
 * Варіант 1
 *
 * Потік 1 — DES (блоковий алгоритм шифрування)
 * Потік 2 — Snefru (алгоритм хешування, власна реалізація)
 * Потік 3 — Алгоритм Рюкзака (Knapsack криптосистема)
 *
 * Кожен потік безперервно обробляє нові дані та виводить результат
 * у своє поле. Підтримуються індивідуальний запуск/зупинка кожного
 * потоку та кнопки «Запустити всі» / «Зупинити всі».
 */

using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab10
{
    public partial class Form1 : Form
    {
        // ── потоки ─────────────────────────────────────────────
        private Thread _t1, _t2, _t3;

        // прапори зупинки (замість застарілого Suspend/Abort)
        private volatile bool _stopT1, _stopT2, _stopT3;
        private volatile bool _pauseT1, _pauseT2, _pauseT3;

        // лічильники ітерацій
        private int _cnt1, _cnt2, _cnt3;

        public Form1()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════
        //  ПОТІК 1 — DES шифрування
        // ════════════════════════════════════════════════════════
        private void ThreadDes()
        {
            var rnd = new Random();
            using (var des = new DESCryptoServiceProvider())
            {
                while (!_stopT1)
                {
                    if (_pauseT1) { Thread.Sleep(50); continue; }

                    try
                    {
                        // генеруємо випадковий 8-байтовий ключ і IV
                        des.GenerateKey();
                        des.GenerateIV();

                        // випадковий текст 8-32 символи
                        int len = rnd.Next(8, 32);
                        var bytes = new byte[len];
                        rnd.NextBytes(bytes);
                        string plainText = Convert.ToBase64String(bytes).Substring(0, len);

                        // шифруємо
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        byte[] cipherBytes;
                        using (var enc = des.CreateEncryptor())
                        {
                            cipherBytes = enc.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                        }
                        string cipher = Convert.ToBase64String(cipherBytes);

                        // дешифруємо
                        byte[] decryptedBytes;
                        using (var dec = des.CreateDecryptor())
                        {
                            decryptedBytes = dec.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                        }
                        string decrypted = Encoding.UTF8.GetString(decryptedBytes);

                        int iter = Interlocked.Increment(ref _cnt1);
                        string line = $"[{iter:D4}] Відкритий: {plainText}\r\n" +
                                      $"       Ключ:    {Convert.ToBase64String(des.Key)}\r\n" +
                                      $"       Шифр:    {cipher}\r\n" +
                                      $"       Розшифр: {decrypted}\r\n" +
                                      new string('─', 55) + "\r\n";

                        AppendText(rtbDes, line);
                        UpdateLabel(lblStatus1, $"DES: ітерація {iter}");
                    }
                    catch { /* потік зупинено — виходимо */ break; }

                    Thread.Sleep(400);
                }
            }
        }

        // ════════════════════════════════════════════════════════
        //  ПОТІК 2 — Snefru хешування (власна реалізація)
        //  Спрощена версія: ітеративне перемішування через XOR+Rotate
        // ════════════════════════════════════════════════════════
        private void ThreadSnefru()
        {
            var rnd = new Random();
            while (!_stopT2)
            {
                if (_pauseT2) { Thread.Sleep(50); continue; }

                try
                {
                    // генеруємо випадкові дані
                    int len = rnd.Next(4, 24);
                    var data = new byte[len];
                    rnd.NextBytes(data);
                    string input = BitConverter.ToString(data).Replace("-", "");

                    // Snefru-подібне хешування (64-bit спрощена версія)
                    ulong hash = SnefruHash(data);

                    int iter = Interlocked.Increment(ref _cnt2);
                    string line = $"[{iter:D4}] Вхід:  {input}\r\n" +
                                  $"       Hash:  {hash:X16}\r\n" +
                                  new string('─', 55) + "\r\n";

                    AppendText(rtbSnefru, line);
                    UpdateLabel(lblStatus2, $"Snefru: ітерація {iter}");
                }
                catch { break; }

                Thread.Sleep(350);
            }
        }

        /// <summary>
        /// Спрощена Snefru-подібна хеш-функція (64 біт).
        /// Принцип: блокова обробка через SHS-подібне перемішування.
        /// </summary>
        private static ulong SnefruHash(byte[] data)
        {
            // ініціалізація стану — "магічні" константи
            ulong[] state = {
                0x243F6A8885A308D3UL,
                0x13198A2E03707344UL,
                0xA4093822299F31D0UL,
                0x082EFA98EC4E6C89UL
            };

            // доповнення до кратного 8 байт
            int padLen = ((data.Length + 8) / 8) * 8;
            var padded = new byte[padLen];
            Array.Copy(data, padded, data.Length);
            padded[data.Length] = 0x80; // bit padding
            // запис довжини в останні 4 байти
            var lenBytes = BitConverter.GetBytes((uint)data.Length);
            Array.Copy(lenBytes, 0, padded, padLen - 4, 4);

            // обробка блоків по 8 байт
            for (int i = 0; i < padded.Length; i += 8)
            {
                ulong block = BitConverter.ToUInt64(padded, i);
                // 8 раундів перемішування
                for (int r = 0; r < 8; r++)
                {
                    state[0] ^= RotL(block + state[1], 7);
                    state[1] ^= RotL(state[0] + state[2], 11);
                    state[2] ^= RotL(state[1] + state[3], 13);
                    state[3] ^= RotL(state[2] + block,    17);
                    block     = RotL(block ^ state[0], 19);
                }
            }
            return state[0] ^ state[1] ^ state[2] ^ state[3];
        }

        private static ulong RotL(ulong x, int n) =>
            (x << n) | (x >> (64 - n));

        // ════════════════════════════════════════════════════════
        //  ПОТІК 3 — Алгоритм Рюкзака (Knapsack)
        // ════════════════════════════════════════════════════════
        private void ThreadKnapsack()
        {
            var rnd = new Random();
            while (!_stopT3)
            {
                if (_pauseT3) { Thread.Sleep(50); continue; }

                try
                {
                    // 1. Генеруємо надростучу послідовність (superincreasing)
                    int n = 8; // 8 елементів = 1 байт
                    var privateKey = GenerateSuperIncreasing(n, rnd);

                    // 2. Вибираємо модуль m > sum(privateKey) і множник w (gcd(w,m)=1)
                    long sum = 0;
                    foreach (var v in privateKey) sum += v;
                    long m = sum + rnd.Next(50, 200);
                    long w = PickCoprime(m, rnd);
                    long wInv = ModInverse(w, m);

                    // 3. Публічний ключ
                    var publicKey = new long[n];
                    for (int i = 0; i < n; i++)
                        publicKey[i] = (w * privateKey[i]) % m;

                    // 4. Шифруємо випадковий байт
                    int plainByte = rnd.Next(0, 256);
                    long cipher = 0;
                    for (int i = 0; i < n; i++)
                        if ((plainByte & (1 << (n - 1 - i))) != 0)
                            cipher += publicKey[i];

                    // 5. Розшифровуємо
                    long c2 = (wInv * cipher) % m;
                    int decrypted = SolveKnapsack(c2, privateKey);

                    bool ok = decrypted == plainByte;

                    int iter = Interlocked.Increment(ref _cnt3);
                    string skPriv  = string.Join(",", privateKey);
                    string skPub   = string.Join(",", publicKey);
                    string line =
                        $"[{iter:D4}] Відкрито:  {plainByte:D3} (0b{ToBinary(plainByte, n)})\r\n" +
                        $"       Приват: [{skPriv}]\r\n" +
                        $"       Публіч: [{skPub}]\r\n" +
                        $"       m={m}, w={w}\r\n" +
                        $"       Шифр:   {cipher}\r\n" +
                        $"       Розшифр:{decrypted:D3}  {(ok ? "✓ OK" : "✗ ПОМИЛКА")}\r\n" +
                        new string('─', 55) + "\r\n";

                    AppendText(rtbKnapsack, line);
                    UpdateLabel(lblStatus3, $"Рюкзак: ітерація {iter} {(ok ? "✓" : "✗")}");
                }
                catch { break; }

                Thread.Sleep(500);
            }
        }

        // ── Надростуча послідовність ──────────────────────────────
        private static long[] GenerateSuperIncreasing(int n, Random rnd)
        {
            var seq  = new long[n];
            long sum = 0;
            for (int i = 0; i < n; i++)
            {
                seq[i] = sum + rnd.Next(1, 20);
                sum += seq[i];
            }
            return seq;
        }

        // ── НСД + розширений алгоритм Евкліда ─────────────────────
        private static long Gcd(long a, long b) => b == 0 ? a : Gcd(b, a % b);

        private static long ModInverse(long a, long m)
        {
            long g = m, x = 0, y = 1;
            long ta = a;
            if (ta == 0) return 0;
            long tg = g;
            long tx = x, ty = y;
            // розширений алгоритм Евкліда
            long old_r = ta, r = tg;
            long old_s = 1,  s = 0;
            while (r != 0)
            {
                long q = old_r / r;
                (old_r, r) = (r, old_r - q * r);
                (old_s, s) = (s, old_s - q * s);
            }
            return ((old_s % m) + m) % m;
        }

        private static long PickCoprime(long m, Random rnd)
        {
            long w;
            do { w = rnd.Next(2, (int)Math.Min(m - 1, 1000)); }
            while (Gcd(w, m) != 1);
            return w;
        }

        // ── Жадібне розшифрування надростучого рюкзака ───────────
        private static int SolveKnapsack(long s, long[] seq)
        {
            int n = seq.Length;
            int result = 0;
            for (int i = n - 1; i >= 0; i--)
            {
                if (s >= seq[i])
                {
                    s -= seq[i];
                    result |= (1 << (n - 1 - i));
                }
            }
            return s == 0 ? result : -1;
        }

        private static string ToBinary(int val, int bits)
        {
            var sb = new StringBuilder(bits);
            for (int i = bits - 1; i >= 0; i--)
                sb.Append((val >> i) & 1);
            return sb.ToString();
        }

        // ════════════════════════════════════════════════════════
        //  THREAD-SAFE ХЕЛПЕРИ
        // ════════════════════════════════════════════════════════
        private void AppendText(RichTextBox rtb, string text)
        {
            if (rtb.InvokeRequired)
                rtb.Invoke(new Action(() => AppendToRtb(rtb, text)));
            else
                AppendToRtb(rtb, text);
        }

        private static void AppendToRtb(RichTextBox rtb, string text)
        {
            rtb.AppendText(text);
            // обмежуємо кількість рядків — не більше 300
            if (rtb.Lines.Length > 300)
            {
                int cut = rtb.GetFirstCharIndexFromLine(50);
                rtb.Select(0, cut);
                rtb.SelectedText = "";
            }
            rtb.ScrollToCaret();
        }

        private void UpdateLabel(Label lbl, string text)
        {
            if (lbl.InvokeRequired)
                lbl.Invoke(new Action(() => lbl.Text = text));
            else
                lbl.Text = text;
        }

        // ════════════════════════════════════════════════════════
        //  КНОПКИ — ПОТІК 1 (DES)
        // ════════════════════════════════════════════════════════
        private void btnStart1_Click(object sender, EventArgs e)
        {
            if (_t1 != null && _t1.IsAlive)
            {
                // відновлюємо після паузи
                _pauseT1 = false;
                btnStart1.Text = "⏸ Пауза 1";
                return;
            }
            _stopT1  = false;
            _pauseT1 = false;
            _t1 = new Thread(ThreadDes) { IsBackground = true, Name = "DES" };
            _t1.Start();
            btnStart1.Text = "⏸ Пауза 1";
            btnStop1.Enabled = true;
        }

        private void btnStop1_Click(object sender, EventArgs e)
        {
            if (_t1 != null && _t1.IsAlive)
            {
                if (!_pauseT1)
                {
                    _pauseT1 = true;
                    btnStart1.Text = "▶ Продовжити 1";
                    UpdateLabel(lblStatus1, "DES: призупинено");
                }
                else
                {
                    _pauseT1 = false;
                    btnStart1.Text = "⏸ Пауза 1";
                }
            }
        }

        // ════════════════════════════════════════════════════════
        //  КНОПКИ — ПОТІК 2 (Snefru)
        // ════════════════════════════════════════════════════════
        private void btnStart2_Click(object sender, EventArgs e)
        {
            if (_t2 != null && _t2.IsAlive)
            {
                _pauseT2 = false;
                btnStart2.Text = "⏸ Пауза 2";
                return;
            }
            _stopT2  = false;
            _pauseT2 = false;
            _t2 = new Thread(ThreadSnefru) { IsBackground = true, Name = "Snefru" };
            _t2.Start();
            btnStart2.Text = "⏸ Пауза 2";
            btnStop2.Enabled = true;
        }

        private void btnStop2_Click(object sender, EventArgs e)
        {
            if (_t2 != null && _t2.IsAlive)
            {
                if (!_pauseT2)
                {
                    _pauseT2 = true;
                    btnStart2.Text = "▶ Продовжити 2";
                    UpdateLabel(lblStatus2, "Snefru: призупинено");
                }
                else
                {
                    _pauseT2 = false;
                    btnStart2.Text = "⏸ Пауза 2";
                }
            }
        }

        // ════════════════════════════════════════════════════════
        //  КНОПКИ — ПОТІК 3 (Рюкзак)
        // ════════════════════════════════════════════════════════
        private void btnStart3_Click(object sender, EventArgs e)
        {
            if (_t3 != null && _t3.IsAlive)
            {
                _pauseT3 = false;
                btnStart3.Text = "⏸ Пауза 3";
                return;
            }
            _stopT3  = false;
            _pauseT3 = false;
            _t3 = new Thread(ThreadKnapsack) { IsBackground = true, Name = "Knapsack" };
            _t3.Start();
            btnStart3.Text = "⏸ Пауза 3";
            btnStop3.Enabled = true;
        }

        private void btnStop3_Click(object sender, EventArgs e)
        {
            if (_t3 != null && _t3.IsAlive)
            {
                if (!_pauseT3)
                {
                    _pauseT3 = true;
                    btnStart3.Text = "▶ Продовжити 3";
                    UpdateLabel(lblStatus3, "Рюкзак: призупинено");
                }
                else
                {
                    _pauseT3 = false;
                    btnStart3.Text = "⏸ Пауза 3";
                }
            }
        }

        // ════════════════════════════════════════════════════════
        //  ЗАПУСТИТИ / ЗУПИНИТИ ВСІ
        // ════════════════════════════════════════════════════════
        private void btnStartAll_Click(object sender, EventArgs e)
        {
            btnStart1_Click(null, null);
            btnStart2_Click(null, null);
            btnStart3_Click(null, null);
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            _stopT1 = _stopT2 = _stopT3 = true;
            btnStart1.Text = "▶ Запустити 1";
            btnStart2.Text = "▶ Запустити 2";
            btnStart3.Text = "▶ Запустити 3";
            UpdateLabel(lblStatus1, "DES: зупинено");
            UpdateLabel(lblStatus2, "Snefru: зупинено");
            UpdateLabel(lblStatus3, "Рюкзак: зупинено");
        }

        // ════════════════════════════════════════════════════════
        //  ОЧИСТИТИ ПОЛЯ
        // ════════════════════════════════════════════════════════
        private void btnClear1_Click(object sender, EventArgs e) => rtbDes.Clear();
        private void btnClear2_Click(object sender, EventArgs e) => rtbSnefru.Clear();
        private void btnClear3_Click(object sender, EventArgs e) => rtbKnapsack.Clear();

        // ════════════════════════════════════════════════════════
        //  ЗАКРИТТЯ ФОРМИ — зупиняємо потоки
        // ════════════════════════════════════════════════════════
        private void Form1_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            _stopT1 = _stopT2 = _stopT3 = true;
            // даємо 300 мс щоб потоки завершились самі (IsBackground = true, тож все ок)
        }
    }
}
