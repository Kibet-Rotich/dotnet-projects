

// double CalculateAverage(int a, int b, int c)
// {
//     double average = ((double)a+b+c)/3;
//     return average;
// }

// Console.WriteLine(CalculateAverage(1,22,3));


// int[] nums = {10,35,45,63,78,63,78,32,45,31};
// int max  = nums[0];

// foreach(int num in nums)
// {
//     if (num > max)
//     {
//         max = num;
//     }
// }

// Console.WriteLine(max);



// double total = 0;
// while (true)
// {
//     Console.WriteLine("Enter a name or a number: ");
//     var input = Console.ReadLine();

//     int number;

//     if(int.TryParse(input, out number))
//     {
//         if (number > 100)
//         {
//             total+=number;
//         }
//         if(number == 0)
//         {
//             break;
//         }
//     }
//     else
//     {
//         if(input == "N")
//         {
//             break;
//         }
//         else
//         {
//             Console.WriteLine(input);
//         }
        
//     }


// }
// Console.WriteLine(total);

BasicMembership mem1 = new BasicMembership(34,"rotich",560,true,21,true, 12);
PremiumMembership mem = new PremiumMembership(23, "kIBET", 780, false, 12, true, 0);



MembershipReport report = new MembershipReport([mem, mem1]);

report.PrintAllMembersData();
Console.WriteLine(report.GetTotalVisitsByAllMembers());