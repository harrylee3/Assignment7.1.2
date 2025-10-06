// You are given two strings word1 and word2. Merge the strings by adding letters in alternating order,
// starting with word1. If a string is longer than the other, append the additional letters onto the end
// of the merged string. Return the merged string.

string word1 = "ab";
string word2 = "pqrs";

string mergedString = MergeAlternately(word1, word2);

Console.WriteLine(mergedString); // Output: "apbqcr"

string MergeAlternately (string string1, string string2)
{
    string combinedString = string.Empty;

    for (int i = 0; i < Math.Max(string1.Length, string2.Length); i++)
    {
        if (i < string1.Length)
        {
            combinedString += string1[i];
        }
        if (i < string2.Length)
        {
            combinedString += string2[i];
        }
    }

    return combinedString;
}
