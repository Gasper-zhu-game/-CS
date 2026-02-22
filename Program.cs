using System;
using System.Collections.Generic;
using System.Linq;
namespace CSProject {
    class Program {
        static void Main(string[] args) {
            Console.WriteLine("=== C# 项目示例程序 ===\n");
            // 1. 基础数据类型演示
            DemoBasicTypes();
            Console.WriteLine("\n" + new string('-', 40) + "\n");
            // 2. 集合操作演示
            DemoCollections();
            Console.WriteLine("\n" + new string('-', 40) + "\n");
            // 3. 面向对象编程演示
            DemoOOP();
            Console.WriteLine("\n" + new string('-', 40) + "\n");
            // 4. LINQ 查询演示
            DemoLINQ();
            Console.WriteLine("\n程序执行完毕！按任意键退出...");
            Console.ReadKey();
        }
        // 基础数据类型演示
        static void DemoBasicTypes() {
            Console.WriteLine("【基础数据类型演示】");
            int age = 25;
            double salary = 5000.50;
            string name = "张三";
            bool isActive = true;
            Console.WriteLine($"姓名: {name}");
            Console.WriteLine($"年龄: {age}");
            Console.WriteLine($"薪资: {salary:C}");
            Console.WriteLine($"是否活跃: {isActive}");
        }
        // 集合操作演示
        static void DemoCollections() {
            Console.WriteLine("【集合操作演示】");
            // List
            List<string> fruits = new List<string> { "苹果", "香蕉", "橙子", "葡萄" };
            Console.WriteLine("水果列表:");
            foreach (var fruit in fruits) {
                Console.WriteLine($"  - {fruit}");
            }
            // Dictionary
            Dictionary<string, int> scores = new Dictionary<string, int> {
                { "数学", 95 },
                { "英语", 88 },
                { "语文", 92 }
            };
            Console.WriteLine("\n科目成绩:");
            foreach (var kvp in scores) {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }
        }
        // 面向对象编程演示
        static void DemoOOP() {
            Console.WriteLine("【面向对象编程演示】");
            Employee emp1 = new Employee("李四", "工程师", 8000);
            Employee emp2 = new Employee("王五", "设计师", 7000);
            emp1.DisplayInfo();
            emp2.DisplayInfo();
            Console.WriteLine($"员工总数: {Employee.TotalEmployees}");
        }
        // LINQ 查询演示
        static void DemoLINQ() {
            Console.WriteLine("【LINQ 查询演示】");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // 查询偶数
            var evenNumbers = numbers.Where(n => n % 2 == 0);
            Console.WriteLine("偶数:");
            foreach (var num in evenNumbers) {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            // 查询大于5的数字并平方
            var squared = numbers.Where(n => n > 5).Select(n => n * n);
            Console.WriteLine("\n大于5的数字的平方:");
            foreach (var num in squared) {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            // 统计操作
            Console.WriteLine($"\n总和: {numbers.Sum()}");
            Console.WriteLine($"平均值: {numbers.Average():F2}");
            Console.WriteLine($"最大值: {numbers.Max()}");
            Console.WriteLine($"最小值: {numbers.Min()}");
        }
    }
    // 员工类定义
    class Employee {
        public string Name { get; set; }
        public string Position { get; set; }
        public double Salary { get; set; }
        public static int TotalEmployees { get; private set; } = 0;
        public Employee(string name, string position, double salary) {
            Name = name;
            Position = position;
            Salary = salary;
            TotalEmployees++;
        }
        public void DisplayInfo() {
            Console.WriteLine($"姓名: {Name}, 职位: {Position}, 薪资: {Salary:C}");
        }
    }
}