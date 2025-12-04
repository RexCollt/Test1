// See https://aka.ms/new-console-template for more information
int cutter(List<int> list, int pointer, int num)
{
    if (pointer < list.Count - 1)
    { 
        int nextNum = list[pointer + 1];
        if (num + 1 == nextNum)
        {
            list.RemoveAt(pointer + 1);
            return cutter(list, pointer, nextNum);
        }
    }
    return num;
}

void fillList(List<int> list, string s)
{
    string[] numString = s.Split(',');
    foreach (string str in numString)
    {
        list.Add(int.Parse(str));
    }
}

string seqOutput(List<int> list)
{
    string output = "";
    int pointer = 0;
    while (pointer < list.Count)
    {
        if (pointer < list.Count - 1 && list[pointer] + 1 == list[pointer + 1])
        {
            int cutNum = cutter(list, pointer, list[pointer]);
            output += list[pointer] + "-" + cutNum+ ",";
        }
        else
            output += list[pointer] + ",";
        pointer++;
    }
    return output.Remove(output.Length-1);
}

string inputString = Console.ReadLine();
List<int> nums = new List<int>();
fillList(nums, inputString);
Console.WriteLine(seqOutput(nums));
