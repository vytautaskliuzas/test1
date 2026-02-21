using System;
using System.Collections.Generic;
using System.IO;


namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string outputFile = "results.txt";
            if (File.Exists(outputFile)) File.Delete(outputFile);

            Faculty faculty1 = InOutUtils.ReadFaculty("Fak1.txt");
            Faculty faculty2 = InOutUtils.ReadFaculty("Fak2.txt");

            InOutUtils.PrintInit(faculty1, outputFile, "Pradiniai duomenys - ");
            InOutUtils.PrintInit(faculty2, outputFile, "Pradiniai duomenys - ");

            Faculty selected1 = TaskUtils.Select(faculty1);
            Faculty selected2 = TaskUtils.Select(faculty2);

            selected1.Sort();
            selected2.Sort();

            InOutUtils.PrintFaculty(selected1, outputFile, "Studentai viršiję kreditų normą - ");
            InOutUtils.PrintFaculty(selected2, outputFile, "Studentai viršiję kreditų normą - ");

            using (StreamWriter writer = new StreamWriter(outputFile, true))
            {
                writer.WriteLine("Palyginimas:");
                if (selected1 > selected2)
                    writer.WriteLine($"{faculty1.FacultyName} turi daugiau perviršinių studentų.");
                else if (selected1 < selected2)
                    writer.WriteLine($"{faculty2.FacultyName} turi daugiau perviršinių studentų.");
                else
                    writer.WriteLine("Abu fakultetai turi vienodą perviršinių studentų skaičių.");
            }
            Console.WriteLine("Rezultatai išsaugoti results.txt faile.");
        }
    }
    public class Student : IComparable<Student>
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        private List<int> Credits;

        public Student(string surname, string name, string group, List<int> credits)
        {
            Surname = surname;
            Name = name;
            Group = group;
            Credits = new List<int>(credits);
        }
        public int Sum(int ii) // Rekursinis sumos skaičiavimas
        {
            if (ii < 0) return 0;
            return Credits[ii] + Sum(ii - 1);
        }
        public int TotalCredits()
        {
            int total = 0;
            foreach (int c in Credits) total += c;
            return total;
        }
        public List<int> GetCredits()
        {
            return new List<int>(Credits);
        }
        public override string ToString()
        {
            string creditStr = "";
            foreach (int c in Credits)
                creditStr += c + "|";

            return $"|{Group}|{Surname}|{Name}|{creditStr}Sum:{Sum(Credits.Count - 1)}|";
        }
        public int CompareTo(Student other)
        {
            int groupCompare = string.Compare(this.Group, other.Group);
            if (groupCompare != 0) return groupCompare;

            int surnameCompare = string.Compare(this.Surname, other.Surname);
            if (surnameCompare != 0) return surnameCompare;

            return string.Compare(this.Name, other.Name);
        }
        public static bool operator <(Student s1, Student s2)
        { return s1.TotalCredits() < s2.TotalCredits(); }
        public static bool operator >(Student s1, Student s2)
        { return s1.TotalCredits() > s2.TotalCredits(); }
        public static bool operator ==(Student s1, Student s2)
        { return s1.TotalCredits() == s2.TotalCredits(); }
        public static bool operator !=(Student s1, Student s2)
        { return s1.TotalCredits() != s2.TotalCredits(); }

        public override bool Equals(object obj)
        {
            if (obj is Student s) return this.TotalCredits() == s.TotalCredits();
            return false;
        }
        public override int GetHashCode() => TotalCredits().GetHashCode();
    }
    public class Faculty
    {
        public string FacultyName { get; set; }
        public int CreditTarget { get; set; }
        private List<Student> AllStudents = new List<Student>();

        public Faculty(string name, int creditTarget)
        {
            FacultyName = name;
            CreditTarget = creditTarget;
        }
        public void AddStudent(Student s)
        {
            AllStudents.Add(s);
        }

        public void BubbleSort()
        {
            bool flag;
            for (int i = 0; i < AllStudents.Count - 1; i++)
            {
                flag = false;
                for (int j = 0; j < AllStudents.Count - i - 1; j++)
                {
                    if (AllStudents[j].CompareTo(AllStudents[j + 1]) > 0)
                    {
                        flag = true;
                        (AllStudents[j], AllStudents[j + 1]) = (AllStudents[j + 1], AllStudents[j]);
                    }
                }
                if (!flag)
                    break;
            }

        }
        public void SelectionSort()
        {
            for (int i = 0; i < AllStudents.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < AllStudents.Count; j++)
                {
                    if (AllStudents[j].CompareTo(AllStudents[min]) > 0)
                    { min = j; }
                }
                (AllStudents[i], AllStudents[min]) = (AllStudents[min], AllStudents[i]);
            }

        }











        public void Sort()  // Selection Sort pagal CompareTo
        {
            for (int i = 0; i < AllStudents.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < AllStudents.Count; j++)
                {
                    if (AllStudents[j].CompareTo(AllStudents[minIndex]) < 0)
                        minIndex = j;
                }
                Student temp = AllStudents[i];
                AllStudents[i] = AllStudents[minIndex];
                AllStudents[minIndex] = temp;
            }
        }
        public List<Student> OverTargetStudents()
        {
            List<Student> result = new List<Student>();
            foreach (var s in AllStudents)
            {
                if (s.TotalCredits() > CreditTarget)
                    result.Add(s);
            }
            return result;
        }
        public List<Student> GetAllStudents()
        {
            return new List<Student>(AllStudents);
        }
        public static bool operator <(Faculty f1, Faculty f2) => f1.OverTargetStudents().Count < f2.OverTargetStudents().Count;
        public static bool operator >(Faculty f1, Faculty f2) => f1.OverTargetStudents().Count > f2.OverTargetStudents().Count;
        public override bool Equals(object obj)
        {
            if (obj is Faculty f) return this.OverTargetStudents().Count == f.OverTargetStudents().Count;
            return false;
        }
        public override int GetHashCode() => OverTargetStudents().Count.GetHashCode();
    }
    public static class InOutUtils
    {
        private const int GroupWidth = 10;
        private const int SurnameWidth = 15;
        private const int NameWidth = 15;
        private const int CreditsWidth = 10;
        private const int SumWidth = 5;
        public static Faculty ReadFaculty(string fileName)
        {
            string[] lines = File.ReadAllLines(fileName);
            var firstLine = lines[0].Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string name = firstLine[0];
            int creditTarget = int.Parse(firstLine[1]);
            Faculty faculty = new Faculty(name, creditTarget);

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string surname = parts[0];
                string studentName = parts[1];
                string group = parts[2];
                List<int> credits = new List<int>();
                for (int j = 3; j < parts.Length; j++)
                    credits.Add(int.Parse(parts[j]));
                faculty.AddStudent(new Student(surname, studentName, group, credits));
            }

            return faculty;
        }
        public static void PrintInit(Faculty faculty, string fileName, string header)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine(header);
                writer.WriteLine($"Fakultetas: {faculty.FacultyName}, Kreditų norma: {faculty.CreditTarget}");
                PrintTableHeader(writer);

                foreach (var s in faculty.GetAllStudents())
                {
                    writer.WriteLine(StudentLine(s));
                }
                writer.WriteLine();
            }
        }
        public static void PrintFaculty(Faculty faculty, string fileName, string header)  // Atrinktų studentų spausdinimas (viršijusių normą)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine(header);
                writer.WriteLine($"Fakultetas: {faculty.FacultyName}, Kreditų norma: {faculty.CreditTarget}");
                PrintTableHeader(writer);

                foreach (var s in faculty.OverTargetStudents())
                {
                    writer.WriteLine(StudentLine(s));
                }
                writer.WriteLine();
            }
        }
        private static void PrintTableHeader(StreamWriter writer)// Pagalbinė funkcija: spausdiname lentelės antraštę
        {
            writer.WriteLine(
                Pad("|Group", GroupWidth) +
                Pad("|Surname", SurnameWidth) +
                Pad("|Name", NameWidth) +
                Pad("|Credits", CreditsWidth) +
                Pad("|Sum|", SumWidth));
            writer.WriteLine(new string('-', GroupWidth + SurnameWidth + NameWidth + CreditsWidth + SumWidth));
        }
        private static string StudentLine(Student s)// Formuojame vieną eilutę studentui su fiksuotu šablonu
        {
            string credits = string.Join(",", s.GetCredits());
            return
                Pad("|" + s.Group, GroupWidth) +
                Pad("|" + s.Surname, SurnameWidth) +
                Pad("|" + s.Name, NameWidth) +
                Pad("|" + credits, CreditsWidth) +
                Pad("|" + s.Sum(s.GetCredits().Count - 1).ToString() + "|", SumWidth);
        }
        private static string Pad(string text, int width)// Užpildo tarpais arba sutrumpina iki fiksuoto pločio
        {
            if (text.Length > width) return text.Substring(0, width);
            return text.PadRight(width);
        }
    }
    public static class TaskUtils
    {
        public static Faculty Select(Faculty faculty) // ===== Studentų atrinkimas pagal normą =====
        {
            Faculty selected = new Faculty(faculty.FacultyName, faculty.CreditTarget);
            foreach (var s in faculty.OverTargetStudents())
                selected.AddStudent(s);
            return selected;
        }
    }
}