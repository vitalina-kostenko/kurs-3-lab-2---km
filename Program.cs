using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab3_Subnets
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Лабораторна робота №3 ===");
            Console.WriteLine("Принципи організації підмереж");
            Console.WriteLine("Варіант 2\n");

            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();
            Task7();
            Task8();
        }

        #region Task 1 — IP-адреса мережі та маска → кількість підмереж та вузлів

        static void Task1()
        {
            PrintHeader("ЗАВДАННЯ 1: Визначення кількості підмереж та вузлів");
            Console.WriteLine("Дано: IP-адреса мережі 130.20.0.0, маска 255.255.128.0\n");

            string ip = "130.20.0.0";
            string mask = "255.255.128.0";

            var (ipClass, N) = GetClass(ip);
            int P = PrefixFromMask(mask);
            int S = P - N;
            int H = 32 - P;
            long Ksub = 1L << S;
            long Khosts = (1L << H) - 2;

            Console.WriteLine($"IP-адреса {ip} належить до класу {ipClass}, N = {N} бітів");
            Console.WriteLine($"Масці {mask} відповідає префікс /{P}, P = {P} бітів");
            Console.WriteLine();
            Console.WriteLine("Формули: N + S + H = 32, P = N + S, P + H = 32");
            Console.WriteLine();
            Console.WriteLine($"S = P − N = {P} − {N} = {S} біт(ів)");
            Console.WriteLine($"H = 32 − P = 32 − {P} = {H} бітів");
            Console.WriteLine();
            Console.WriteLine($"Кількість підмереж:  K = 2^{S} = {Ksub}");
            Console.WriteLine($"Кількість вузлів:    K = 2^{H} − 2 = {(1L << H)} − 2 = {Khosts}");
            Console.WriteLine();
        }

        #endregion

        #region Task 2 — Розбиття на задану кількість підмереж

        static void Task2()
        {
            PrintHeader("ЗАВДАННЯ 2: Розбиття мережі на задану кількість підмереж");
            Console.WriteLine("Дано: IP-мережа 180.20.0.0, кількість підмереж = 32\n");

            string ip = "180.20.0.0";
            int Kreq = 32;

            var (ipClass, N) = GetClass(ip);

            int Y = Kreq - 1;
            string Ybin = Convert.ToString(Y, 2);
            int S = Ybin.Length;
            int P = N + S;
            int H = 32 - P;
            string mask = MaskFromPrefix(P);
            long Khosts = (1L << H) - 2;
            long Ktotal = Khosts * Kreq;

            Console.WriteLine($"IP-адреса {ip} належить до класу {ipClass}, N = {N} бітів");
            Console.WriteLine();
            Console.WriteLine($"Y = K_підмереж − 1 = {Kreq} − 1 = {Y}");
            Console.WriteLine($"Y₁₀ = {Y} → Y₂ = {Ybin}");
            Console.WriteLine($"Кількість бітів S = {S}");
            Console.WriteLine();
            Console.WriteLine($"P = N + S = {N} + {S} = {P} бітів");
            Console.WriteLine($"H = 32 − P = 32 − {P} = {H} бітів");
            Console.WriteLine($"Префікс: /{P}, маска: {mask}");
            Console.WriteLine();
            Console.WriteLine($"K_вузлів = 2^{H} − 2 = {(1L << H)} − 2 = {Khosts}");
            Console.WriteLine($"K_вузлів_загальна = {Khosts} × {Kreq} = {Ktotal}");
            Console.WriteLine();
        }

        #endregion

        #region Task 3 — Розбиття за заданою кількістю вузлів

        static void Task3()
        {
            PrintHeader("ЗАВДАННЯ 3: Розбиття мережі за кількістю вузлів");
            Console.WriteLine("Дано: IP-мережа 180.20.0.0, кількість вузлів у підмережі = 1000\n");

            string ip = "180.20.0.0";
            int hostsReq = 1000;

            var (ipClass, N) = GetClass(ip);

            int X = hostsReq + 2 - 1;
            string Xbin = Convert.ToString(X, 2);
            int H = Xbin.Length;
            int S = 32 - N - H;
            int P = N + S;
            string mask = MaskFromPrefix(P);
            long Ksub = 1L << S;
            long Khosts = (1L << H) - 2;
            long Ktotal = Khosts * Ksub;

            Console.WriteLine($"IP-адреса {ip} належить до класу {ipClass}, N = {N} бітів");
            Console.WriteLine();
            Console.WriteLine($"X = K_вузлів + 2 − 1 = {hostsReq} + 2 − 1 = {X}");
            Console.WriteLine($"X₁₀ = {X} → X₂ = {Xbin}");
            Console.WriteLine($"Кількість бітів H = {H}");
            Console.WriteLine();
            Console.WriteLine($"S = 32 − N − H = 32 − {N} − {H} = {S} бітів");
            Console.WriteLine($"P = 32 − H = 32 − {H} = {P} бітів");
            Console.WriteLine($"Префікс: /{P}, маска: {mask}");
            Console.WriteLine();
            Console.WriteLine($"K_підмереж = 2^{S} = {Ksub}");
            Console.WriteLine($"K_вузлів   = 2^{H} − 2 = {(1L << H)} − 2 = {Khosts}");
            Console.WriteLine($"K_вузлів_загальна = {Khosts} × {Ksub} = {Ktotal}");
            Console.WriteLine();
        }

        #endregion

        #region Task 4 — Метод CIDR

        static void Task4()
        {
            PrintHeader("ЗАВДАННЯ 4: Розбиття з використанням CIDR");
            Console.WriteLine("Дано: IP-мережа 128.0.0.0, CIDR-маска 128.0.0.0, маска підмережі 192.0.0.0\n");

            string cidrMask = "128.0.0.0";
            string subMask = "192.0.0.0";

            int C = PrefixFromMask(cidrMask);
            int P = PrefixFromMask(subMask);
            int S = P - C;
            int H = 32 - P;
            long Ksub = 1L << S;
            long Khosts = (1L << H) - 2;
            long Ktotal = Khosts * Ksub;

            Console.WriteLine($"CIDR-маска {cidrMask} → CIDR-префікс /{C}, C = {C} біт(ів)");
            Console.WriteLine($"Маска підмережі {subMask} → префікс /{P}, P = {P} біт(ів)");
            Console.WriteLine();
            Console.WriteLine("Формули: C + S + H = 32, P = C + S, P + H = 32");
            Console.WriteLine();
            Console.WriteLine($"S = P − C = {P} − {C} = {S} біт(ів)");
            Console.WriteLine($"H = 32 − P = 32 − {P} = {H} бітів");
            Console.WriteLine();
            Console.WriteLine($"K_підмереж = 2^{S} = {Ksub}");
            Console.WriteLine($"K_вузлів   = 2^{H} − 2 = {(1L << H)} − 2 = {Khosts}");
            Console.WriteLine($"K_вузлів_загальна = {Khosts} × {Ksub} = {Ktotal}");
            Console.WriteLine();
        }

        #endregion

        #region Task 5 — Детальний розрахунок підмереж

        static void Task5()
        {
            PrintHeader("ЗАВДАННЯ 5: Детальний розрахунок параметрів підмереж");
            Console.WriteLine("Дано: IP-мережа 180.20.0.0, кількість вузлів у підмережі = 1000\n");

            string ip = "180.20.0.0";
            int hostsReq = 1000;

            var (ipClass, N) = GetClass(ip);

            int X = hostsReq + 2 - 1;
            string Xbin = Convert.ToString(X, 2);
            int H = Xbin.Length;
            int S = 32 - N - H;
            int P = N + S;
            string mask = MaskFromPrefix(P);
            long Ksub = 1L << S;
            long Khosts = (1L << H) - 2;
            uint step = 1u << H;

            Console.WriteLine($"IP-адреса {ip} належить до класу {ipClass}, N = {N} бітів");
            Console.WriteLine($"X = {hostsReq} + 2 − 1 = {X}, X₂ = {Xbin}, H = {H}");
            Console.WriteLine($"S = 32 − {N} − {H} = {S}, P = /{P}, маска: {mask}");
            Console.WriteLine($"K_підмереж = {Ksub}, K_вузлів = {Khosts}");
            Console.WriteLine();

            string ipBin = IpToBinaryDotted(ip);
            Console.WriteLine($"IP у двійковій системі: {ipBin}");
            Console.WriteLine($"Структура: N={N} | S={S} | H={H}\n");

            uint baseAddr = IpToUint(ip);

            Console.WriteLine($"{"Підмережа",-16} {"IP підмережі",-18} {"Мін. IP",-18} {"Макс. IP",-18} {"Широкомовна",-18}");
            Console.WriteLine(new string('-', 88));

            string[] names = { "Нульова", "Перша", "Друга", "Третя", "Четверта" };

            for (int i = 0; i < (int)Ksub; i++)
            {
                uint netAddr = baseAddr + (uint)i * step;
                uint minHost = netAddr + 1;
                uint maxHost = netAddr + step - 2;
                uint broadcast = netAddr + step - 1;

                string name;
                bool print = false;

                if (i < 5)
                {
                    name = names[i];
                    print = true;
                }
                else if (i == 5 && Ksub > 7)
                {
                    Console.WriteLine($"{"...",-16}");
                    continue;
                }
                else if (i == (int)Ksub - 2)
                {
                    name = "Передостання";
                    print = true;
                }
                else if (i == (int)Ksub - 1)
                {
                    name = "Остання";
                    print = true;
                }
                else
                {
                    continue;
                }

                if (print)
                {
                    Console.WriteLine($"{name,-16} {UintToIp(netAddr),-18} {UintToIp(minHost),-18} {UintToIp(maxHost),-18} {UintToIp(broadcast),-18}");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Загальний вигляд: {ip}/{P}, маска {mask}");
            Console.WriteLine();
        }

        #endregion

        #region Task 6 — Агрегована адреса класової мережі

        static void Task6()
        {
            PrintHeader("ЗАВДАННЯ 6: Агрегована IP-адреса класової мережі");
            Console.WriteLine("Дано: не менше 10 підмереж, 1000 вузлів у підмережі\n");

            int subReq = 10;
            int hostsReq = 1000;

            int Y = subReq - 1;
            string Ybin = Convert.ToString(Y, 2);
            int Smin = Ybin.Length;

            int X = hostsReq + 2 - 1;
            string Xbin = Convert.ToString(X, 2);
            int H = Xbin.Length;

            Console.WriteLine($"Y = {subReq} − 1 = {Y}, Y₂ = {Ybin}, S ≥ {Smin}");
            Console.WriteLine($"X = {hostsReq} + 2 − 1 = {X}, X₂ = {Xbin}, H = {H}");
            Console.WriteLine();

            var classes = new[] { ("A", 8), ("B", 16), ("C", 24) };
            var romanNames = new[] { "I", "II", "III" };

            Console.WriteLine($"{"Варіант",-12} {"N",-6} {"S",-6} {"H",-6} {"Результат",-20}");
            Console.WriteLine(new string('-', 50));

            int chosenN = -1;
            int chosenS = -1;
            string chosenClass = "";
            string chosenVariant = "";
            long bestDiff = long.MaxValue;

            for (int i = 0; i < classes.Length; i++)
            {
                var (cls, n) = classes[i];
                int total = n + Smin + H;
                if (total <= 32)
                {
                    int sActual = 32 - n - H;
                    long ksub = 1L << sActual;
                    long diff = Math.Abs(ksub - subReq);
                    Console.WriteLine($"{romanNames[i],-12} {n,-6} {sActual,-6} {H,-6} {"Підходить (K=" + ksub + ")",-20}");
                    if (diff < bestDiff)
                    {
                        bestDiff = diff;
                        chosenN = n;
                        chosenS = sActual;
                        chosenClass = cls;
                        chosenVariant = romanNames[i];
                    }
                }
                else
                {
                    Console.WriteLine($"{romanNames[i],-12} {n,-6} {"≥" + Smin,-6} {H,-6} {"Не підходить",-20}");
                }
            }

            Console.WriteLine();

            int P = chosenN + chosenS;
            long Ksub = 1L << chosenS;
            long Khosts = (1L << H) - 2;
            string mask = MaskFromPrefix(P);

            string exampleIp = chosenN switch { 8 => "10.0.0.0", 16 => "170.200.0.0", _ => "192.168.1.0" };

            Console.WriteLine($"Обрано варіант {chosenVariant} (клас {chosenClass}): N={chosenN}, S={chosenS}, H={H}");
            Console.WriteLine($"K_підмереж = 2^{chosenS} = {Ksub} ≥ {subReq} ✓");
            Console.WriteLine($"K_вузлів = 2^{H} − 2 = {Khosts} ≥ {hostsReq} ✓");
            Console.WriteLine();
            Console.WriteLine($"P = N + S = {chosenN} + {chosenS} = {P}, маска: {mask}");
            Console.WriteLine($"Сумарна (агрегована) адреса: {exampleIp}/{P}");
            Console.WriteLine();
        }

        #endregion

        #region Task 7 — Агрегована адреса безкласової мережі

        static void Task7()
        {
            PrintHeader("ЗАВДАННЯ 7: Агрегована IP-адреса безкласової мережі");
            Console.WriteLine("Дано: не менше 26 підмереж, 1250 вузлів у підмережі\n");

            int subReq = 26;
            int hostsReq = 1250;

            int Y = subReq - 1;
            string Ybin = Convert.ToString(Y, 2);
            int S = Ybin.Length;

            int X = hostsReq + 2 - 1;
            string Xbin = Convert.ToString(X, 2);
            int H = Xbin.Length;

            int C = 32 - S - H;
            int P = C + S;
            long Ksub = 1L << S;
            long Khosts = (1L << H) - 2;

            string cidrMask = MaskFromPrefix(C);
            string subMask = MaskFromPrefix(P);

            Console.WriteLine($"Y = {subReq} − 1 = {Y}, Y₂ = {Ybin}, S = {S}");
            Console.WriteLine($"X = {hostsReq} + 2 − 1 = {X}, X₂ = {Xbin}, H = {H}");
            Console.WriteLine();
            Console.WriteLine($"C = 32 − S − H = 32 − {S} − {H} = {C} бітів");
            Console.WriteLine($"P = C + S = {C} + {S} = {P} бітів");
            Console.WriteLine();
            Console.WriteLine($"K_підмереж = 2^{S} = {Ksub} ≥ {subReq} ✓");
            Console.WriteLine($"K_вузлів = 2^{H} − 2 = {(1L << H)} − 2 = {Khosts} ≥ {hostsReq} ✓");
            Console.WriteLine();
            Console.WriteLine($"CIDR-префікс: /{C}, CIDR-маска: {cidrMask}");
            Console.WriteLine($"Префікс підмережі: /{P}, маска: {subMask}");
            Console.WriteLine();

            string exampleIp = "170.200.0.0";
            Console.WriteLine($"Сумарна (агрегована) адреса: {exampleIp}/{P}");
            Console.WriteLine($"за умови застосування CIDR-префіксу /{C}");
            Console.WriteLine();
        }

        #endregion

        #region Task 8 — Агрегація набору IP-адрес

        static void Task8()
        {
            PrintHeader("ЗАВДАННЯ 8: Агрегація набору IP-адрес підмереж");

            var addresses = new (string ip, int prefix)[]
            {
                ("159.123.56.0", 26),
                ("159.153.63.0", 25),
                ("159.129.52.0", 26),
                ("159.138.68.0", 25),
            };

            Console.WriteLine("Дано:");
            foreach (var (ip, pfx) in addresses)
                Console.WriteLine($"  {ip} /{pfx}");
            Console.WriteLine();

            Console.WriteLine("IP-адреси у двійковій системі:");
            var bins = new List<string>();
            foreach (var (ip, pfx) in addresses)
            {
                string bin = IpToBinaryDotted(ip);
                string flat = IpToBinaryFlat(ip);
                bins.Add(flat);
                Console.WriteLine($"  {ip,-18} → {bin}");
            }
            Console.WriteLine();

            int commonLen = 0;
            for (int i = 0; i < 32; i++)
            {
                char bit = bins[0][i];
                if (bins.All(b => b[i] == bit))
                    commonLen = i + 1;
                else
                    break;
            }

            string commonPrefix = bins[0][..commonLen];
            string aggFlat = commonPrefix + new string('0', 32 - commonLen);
            string aggIp = FlatBinToIp(aggFlat);
            string aggMask = MaskFromPrefix(commonLen);

            Console.WriteLine($"Загальна співпадаюча послідовність: {commonPrefix}");
            Console.WriteLine($"Кількість співпадаючих бітів: {commonLen}");
            Console.WriteLine();
            Console.WriteLine($"Агрегована адреса (двійкова): {FormatBinDotted(aggFlat)}");
            Console.WriteLine($"Маска (двійкова):             {FormatBinDotted(new string('1', commonLen) + new string('0', 32 - commonLen))}");
            Console.WriteLine();
            Console.WriteLine($"Сумарна (агрегована) IP-адреса: {aggIp}/{commonLen}");
            Console.WriteLine($"Маска: {aggMask}");
            Console.WriteLine();
        }

        #endregion

        #region Helpers

        static void PrintHeader(string title)
        {
            Console.WriteLine(new string('=', 70));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 70));
        }

        static (string ipClass, int N) GetClass(string ip)
        {
            int first = int.Parse(ip.Split('.')[0]);
            if (first < 128) return ("A", 8);
            if (first < 192) return ("B", 16);
            return ("C", 24);
        }

        static int PrefixFromMask(string mask)
        {
            string flat = IpToBinaryFlat(mask);
            int count = 0;
            foreach (char c in flat)
            {
                if (c == '1') count++;
                else break;
            }
            return count;
        }

        static string MaskFromPrefix(int prefix)
        {
            string bits = new string('1', prefix) + new string('0', 32 - prefix);
            return FlatBinToIp(bits);
        }

        static uint IpToUint(string ip)
        {
            var parts = ip.Split('.').Select(int.Parse).ToArray();
            return ((uint)parts[0] << 24) | ((uint)parts[1] << 16) |
                   ((uint)parts[2] << 8) | (uint)parts[3];
        }

        static string UintToIp(uint val)
        {
            return $"{(val >> 24) & 0xFF}.{(val >> 16) & 0xFF}.{(val >> 8) & 0xFF}.{val & 0xFF}";
        }

        static string IpToBinaryDotted(string ip)
        {
            return string.Join(".", ip.Split('.').Select(p => Convert.ToString(int.Parse(p), 2).PadLeft(8, '0')));
        }

        static string IpToBinaryFlat(string ip)
        {
            return string.Concat(ip.Split('.').Select(p => Convert.ToString(int.Parse(p), 2).PadLeft(8, '0')));
        }

        static string FlatBinToIp(string flat)
        {
            var octets = Enumerable.Range(0, 4).Select(i => Convert.ToInt32(flat.Substring(i * 8, 8), 2));
            return string.Join(".", octets);
        }

        static string FormatBinDotted(string flat)
        {
            return string.Join(".", Enumerable.Range(0, 4).Select(i => flat.Substring(i * 8, 8)));
        }

        #endregion
    }
}
