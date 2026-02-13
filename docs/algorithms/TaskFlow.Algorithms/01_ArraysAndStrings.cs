namespace TaskFlow.Algorithms;

/// <summary>
/// Arrays & Strings - Day 1-2 Algorithm Practice
///
/// INTERVIEW TIP: When asked array/string questions, always clarify:
/// 1. Can the array be modified?
/// 2. Is it sorted?
/// 3. Are there duplicates?
/// 4. What should happen with edge cases (empty, single element)?
/// </summary>
public static class ArraysAndStrings
{
    #region Problem 1: Two Sum (LeetCode #1 - Easy)
    /// <summary>
    /// Given an array of integers and a target, return indices of two numbers that add up to target.
    ///
    /// APPROACH: Hash Map - O(n) time, O(n) space
    /// - Store each number's index as we iterate
    /// - For each number, check if (target - number) exists in map
    ///
    /// WHY HASH MAP?
    /// - Brute force is O(n²) - check every pair
    /// - Hash map lookup is O(1), so total is O(n)
    /// </summary>
    public static int[] TwoSum(int[] nums, int target)
    {
        // Dictionary stores: number -> its index
        var map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            // Check if we've seen the complement before
            if (map.TryGetValue(complement, out int complementIndex))
            {
                return [complementIndex, i];
            }

            // Store current number (handle duplicates by storing later index)
            map[nums[i]] = i;
        }

        return []; // No solution found
    }
    #endregion

    #region Problem 2: Valid Anagram (LeetCode #242 - Easy)
    /// <summary>
    /// Given two strings, return true if one is an anagram of the other.
    /// Anagram: same characters, different arrangement.
    ///
    /// APPROACH 1: Sorting - O(n log n) time, O(n) space
    /// APPROACH 2: Character Count - O(n) time, O(1) space (26 letters)
    ///
    /// We use Approach 2 (optimal)
    /// </summary>
    public static bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length) return false;

        // Count characters (assuming lowercase English letters)
        var count = new int[26];

        for (int i = 0; i < s.Length; i++)
        {
            count[s[i] - 'a']++; // Increment for s
            count[t[i] - 'a']--; // Decrement for t
        }

        // If anagram, all counts should be 0
        return count.All(c => c == 0);
    }

    // Alternative using Dictionary (for Unicode support)
    public static bool IsAnagramUnicode(string s, string t)
    {
        if (s.Length != t.Length) return false;

        var charCount = new Dictionary<char, int>();

        foreach (char c in s)
        {
            charCount[c] = charCount.GetValueOrDefault(c, 0) + 1;
        }

        foreach (char c in t)
        {
            if (!charCount.TryGetValue(c, out int count) || count == 0)
                return false;
            charCount[c]--;
        }

        return true;
    }
    #endregion

    #region Problem 3: Contains Duplicate (LeetCode #217 - Easy)
    /// <summary>
    /// Given an integer array, return true if any value appears at least twice.
    ///
    /// APPROACH: HashSet - O(n) time, O(n) space
    /// - HashSet.Add returns false if element already exists
    /// </summary>
    public static bool ContainsDuplicate(int[] nums)
    {
        var seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (!seen.Add(num)) // Add returns false if already exists
                return true;
        }

        return false;
    }
    #endregion

    #region Problem 4: Best Time to Buy and Sell Stock (LeetCode #121 - Easy)
    /// <summary>
    /// Given array of stock prices, find max profit from one buy and one sell.
    /// Must buy before sell.
    ///
    /// APPROACH: Track minimum price seen so far - O(n) time, O(1) space
    /// - For each price, calculate profit if we sold today
    /// - Update max profit and minimum price
    /// </summary>
    public static int MaxProfit(int[] prices)
    {
        if (prices.Length < 2) return 0;

        int minPrice = prices[0];
        int maxProfit = 0;

        for (int i = 1; i < prices.Length; i++)
        {
            // Could we make profit selling today?
            int profitToday = prices[i] - minPrice;
            maxProfit = Math.Max(maxProfit, profitToday);

            // Update minimum price for future days
            minPrice = Math.Min(minPrice, prices[i]);
        }

        return maxProfit;
    }
    #endregion

    #region Problem 5: Valid Palindrome (LeetCode #125 - Easy)
    /// <summary>
    /// Check if string is palindrome, considering only alphanumeric chars.
    ///
    /// APPROACH: Two Pointers - O(n) time, O(1) space
    /// - Left pointer starts at beginning
    /// - Right pointer starts at end
    /// - Skip non-alphanumeric, compare characters
    /// </summary>
    public static bool IsPalindrome(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            // Skip non-alphanumeric from left
            while (left < right && !char.IsLetterOrDigit(s[left]))
                left++;

            // Skip non-alphanumeric from right
            while (left < right && !char.IsLetterOrDigit(s[right]))
                right--;

            // Compare (case-insensitive)
            if (char.ToLower(s[left]) != char.ToLower(s[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }
    #endregion

    #region Problem 6: Product of Array Except Self (LeetCode #238 - Medium)
    /// <summary>
    /// Given array nums, return array where each element is product of all others.
    /// Cannot use division. Must be O(n).
    ///
    /// APPROACH: Prefix and Suffix products - O(n) time, O(1) extra space
    /// - First pass: calculate prefix products (products of all elements before i)
    /// - Second pass: multiply by suffix products (products of all elements after i)
    ///
    /// INTERVIEW TIP: This is a classic "trick" problem. The insight is to
    /// separate the problem into "left side" and "right side" products.
    /// </summary>
    public static int[] ProductExceptSelf(int[] nums)
    {
        int n = nums.Length;
        int[] result = new int[n];

        // First pass: prefix products
        // result[i] = product of all elements before i
        result[0] = 1;
        for (int i = 1; i < n; i++)
        {
            result[i] = result[i - 1] * nums[i - 1];
        }

        // Second pass: multiply by suffix products
        // suffix = product of all elements after i
        int suffix = 1;
        for (int i = n - 1; i >= 0; i--)
        {
            result[i] *= suffix;
            suffix *= nums[i];
        }

        return result;
    }
    #endregion

    #region Problem 7: Maximum Subarray (LeetCode #53 - Medium)
    /// <summary>
    /// Find contiguous subarray with largest sum.
    ///
    /// APPROACH: Kadane's Algorithm - O(n) time, O(1) space
    /// - Track current sum and max sum
    /// - If current sum goes negative, reset to 0 (start fresh)
    ///
    /// KEY INSIGHT: A negative prefix never helps. If sum becomes negative,
    /// any future subarray is better off starting fresh.
    /// </summary>
    public static int MaxSubArray(int[] nums)
    {
        int maxSum = nums[0];
        int currentSum = 0;

        foreach (int num in nums)
        {
            // Either extend current subarray or start new one
            currentSum = Math.Max(num, currentSum + num);
            maxSum = Math.Max(maxSum, currentSum);
        }

        return maxSum;
    }
    #endregion

    #region Problem 8: Merge Sorted Arrays (LeetCode #88 - Easy)
    /// <summary>
    /// Merge nums2 into nums1 (nums1 has enough space).
    /// Both arrays are sorted.
    ///
    /// APPROACH: Three Pointers from End - O(m+n) time, O(1) space
    /// - Start from the end to avoid overwriting
    ///
    /// WHY FROM END?
    /// If we start from beginning, we'd overwrite nums1's elements.
    /// From end, we place largest elements first, never overwriting unprocessed elements.
    /// </summary>
    public static void MergeSortedArrays(int[] nums1, int m, int[] nums2, int n)
    {
        int p1 = m - 1;     // Pointer for nums1's elements
        int p2 = n - 1;     // Pointer for nums2's elements
        int p = m + n - 1;  // Pointer for placement position

        while (p2 >= 0)
        {
            if (p1 >= 0 && nums1[p1] > nums2[p2])
            {
                nums1[p] = nums1[p1];
                p1--;
            }
            else
            {
                nums1[p] = nums2[p2];
                p2--;
            }
            p--;
        }
    }
    #endregion

    #region Problem 9: Reverse String (LeetCode #344 - Easy)
    /// <summary>
    /// Reverse string in-place.
    ///
    /// APPROACH: Two Pointers - O(n) time, O(1) space
    /// - Swap characters from both ends moving toward center
    /// </summary>
    public static void ReverseString(char[] s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            // Swap using tuple (C# 7+)
            (s[left], s[right]) = (s[right], s[left]);
            left++;
            right--;
        }
    }
    #endregion

    #region Problem 10: Longest Substring Without Repeating Characters (LeetCode #3 - Medium)
    /// <summary>
    /// Find length of longest substring without repeating characters.
    ///
    /// APPROACH: Sliding Window with HashSet - O(n) time, O(min(m,n)) space
    /// - Expand window by moving right pointer
    /// - When duplicate found, shrink window from left until no duplicates
    ///
    /// SLIDING WINDOW PATTERN:
    /// Many substring problems use this pattern. The window represents
    /// a valid state, and we expand/contract to maintain validity.
    /// </summary>
    public static int LengthOfLongestSubstring(string s)
    {
        var charSet = new HashSet<char>();
        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            // Shrink window until no duplicate
            while (charSet.Contains(s[right]))
            {
                charSet.Remove(s[left]);
                left++;
            }

            // Add current character and update max
            charSet.Add(s[right]);
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }

    // Optimized version using Dictionary for direct jump
    public static int LengthOfLongestSubstringOptimized(string s)
    {
        var lastSeen = new Dictionary<char, int>();
        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            if (lastSeen.TryGetValue(s[right], out int lastIndex))
            {
                // Jump left pointer past the previous occurrence
                left = Math.Max(left, lastIndex + 1);
            }

            lastSeen[s[right]] = right;
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }
    #endregion
}

/// <summary>
/// Big O Complexity Summary for Arrays/Strings:
///
/// Common Operations:
/// - Access by index: O(1)
/// - Search (unsorted): O(n)
/// - Search (sorted): O(log n) with binary search
/// - Insert/Delete at end: O(1) amortized for dynamic arrays
/// - Insert/Delete at beginning/middle: O(n)
///
/// Common Patterns:
/// 1. Two Pointers - when you need to track two positions
/// 2. Sliding Window - for subarray/substring problems
/// 3. Hash Map - for O(1) lookups (Two Sum pattern)
/// 4. Prefix Sum/Product - for range queries
/// 5. Kadane's Algorithm - for max subarray problems
/// </summary>
public static class ComplexityReference { }
