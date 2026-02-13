using TaskFlow.Algorithms;

Console.WriteLine("=== Algorithm Practice - Arrays & Strings ===\n");

// Test Two Sum
Console.WriteLine("1. Two Sum:");
var twoSumResult = ArraysAndStrings.TwoSum([2, 7, 11, 15], 9);
Console.WriteLine($"   Input: [2,7,11,15], target=9 -> Output: [{string.Join(",", twoSumResult)}] (Expected: [0,1])");

// Test Valid Anagram
Console.WriteLine("\n2. Valid Anagram:");
Console.WriteLine($"   'anagram', 'nagaram' -> {ArraysAndStrings.IsAnagram("anagram", "nagaram")} (Expected: True)");
Console.WriteLine($"   'rat', 'car' -> {ArraysAndStrings.IsAnagram("rat", "car")} (Expected: False)");

// Test Contains Duplicate
Console.WriteLine("\n3. Contains Duplicate:");
Console.WriteLine($"   [1,2,3,1] -> {ArraysAndStrings.ContainsDuplicate([1, 2, 3, 1])} (Expected: True)");
Console.WriteLine($"   [1,2,3,4] -> {ArraysAndStrings.ContainsDuplicate([1, 2, 3, 4])} (Expected: False)");

// Test Max Profit
Console.WriteLine("\n4. Best Time to Buy and Sell Stock:");
Console.WriteLine($"   [7,1,5,3,6,4] -> {ArraysAndStrings.MaxProfit([7, 1, 5, 3, 6, 4])} (Expected: 5)");
Console.WriteLine($"   [7,6,4,3,1] -> {ArraysAndStrings.MaxProfit([7, 6, 4, 3, 1])} (Expected: 0)");

// Test Palindrome
Console.WriteLine("\n5. Valid Palindrome:");
Console.WriteLine($"   'A man, a plan, a canal: Panama' -> {ArraysAndStrings.IsPalindrome("A man, a plan, a canal: Panama")} (Expected: True)");
Console.WriteLine($"   'race a car' -> {ArraysAndStrings.IsPalindrome("race a car")} (Expected: False)");

// Test Product Except Self
Console.WriteLine("\n6. Product Except Self:");
var productResult = ArraysAndStrings.ProductExceptSelf([1, 2, 3, 4]);
Console.WriteLine($"   [1,2,3,4] -> [{string.Join(",", productResult)}] (Expected: [24,12,8,6])");

// Test Max Subarray
Console.WriteLine("\n7. Maximum Subarray (Kadane's Algorithm):");
Console.WriteLine($"   [-2,1,-3,4,-1,2,1,-5,4] -> {ArraysAndStrings.MaxSubArray([-2, 1, -3, 4, -1, 2, 1, -5, 4])} (Expected: 6)");

// Test Longest Substring
Console.WriteLine("\n8. Longest Substring Without Repeating Characters:");
Console.WriteLine($"   'abcabcbb' -> {ArraysAndStrings.LengthOfLongestSubstring("abcabcbb")} (Expected: 3)");
Console.WriteLine($"   'pwwkew' -> {ArraysAndStrings.LengthOfLongestSubstring("pwwkew")} (Expected: 3)");

Console.WriteLine("\n=== All tests completed! ===");
