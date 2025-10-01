// 變數資料類型運算子範例與說明

using System;

class Program
{
    static void Main()
    {
        // 1. is 運算子：判斷物件是否為指定型別
        object obj = "Hello";
        if (obj is string)
        {
            Console.WriteLine("obj 是 string 型別");
        }

        // 2. as 運算子：嘗試將物件轉型為指定型別，失敗時回傳 null
        object obj2 = "World";
        string? str = obj2 as string;
        if (str != null)
        {
            Console.WriteLine($"轉型成功：{str}");
        }

        // 3. 顯式型別轉換 (cast)：將 double 轉為 int
        double d = 3.14;
        int i = (int)d; // 小數部分會被截斷
        Console.WriteLine($"顯式轉型結果：{i}");

        // 4. typeof 運算子：取得型別的 Type 物件
        Type t = typeof(int);
        Console.WriteLine($"int 的完整型別名稱：{t.FullName}");

        // 5. default 運算子：取得型別的預設值
        int defaultInt = default;
        bool defaultBool = default;
        Console.WriteLine($"int 的預設值：{defaultInt}");
        Console.WriteLine($"bool 的預設值：{defaultBool}");

        // 6. Null 合併運算子 ??：左側為 null 時回傳右側值
        string? name = null;
        string displayName = name ?? "未命名";
        Console.WriteLine($"顯示名稱：{displayName}");

        // 7. Null 合併賦值運算子 ??=：若變數為 null，則賦值為右側
        string? nickname = null;
        nickname ??= "預設暱稱";
        Console.WriteLine($"暱稱：{nickname}");
    }
}