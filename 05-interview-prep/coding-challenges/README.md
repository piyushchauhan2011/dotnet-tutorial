# Coding Challenges

## LeetCode-Style Problems Solved in C#

### 1. Two Sum

**Problem:** Given an array of integers, return indices of the two numbers that add up to a target.

**Solution:**

```csharp
public int[] TwoSum(int[] nums, int target)
{
    var map = new Dictionary<int, int>();
    for (int i = 0; i < nums.Length; i++)
    {
        int complement = target - nums[i];
        if (map.ContainsKey(complement))
        {
            return new[] { map[complement], i };
        }
        map[nums[i]] = i;
    }
    return Array.Empty<int>();
}
```

### 2. Reverse Linked List

**Problem:** Reverse a singly linked list.

**Solution:**

```csharp
public ListNode ReverseList(ListNode head)
{
    ListNode prev = null;
    ListNode current = head;
    
    while (current != null)
    {
        ListNode next = current.next;
        current.next = prev;
        prev = current;
        current = next;
    }
    
    return prev;
}
```

### 3. Valid Parentheses

**Problem:** Determine if a string has valid parentheses.

**Solution:**

```csharp
public bool IsValid(string s)
{
    var stack = new Stack<char>();
    var pairs = new Dictionary<char, char>
    {
        { '(', ')' },
        { '[', ']' },
        { '{', '}' }
    };
    
    foreach (char c in s)
    {
        if (pairs.ContainsKey(c))
        {
            stack.Push(c);
        }
        else if (stack.Count == 0 || pairs[stack.Pop()] != c)
        {
            return false;
        }
    }
    
    return stack.Count == 0;
}
```

### 4. Binary Search

**Problem:** Implement binary search.

**Solution:**

```csharp
public int BinarySearch(int[] nums, int target)
{
    int left = 0;
    int right = nums.Length - 1;
    
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        
        if (nums[mid] == target)
            return mid;
        else if (nums[mid] < target)
            left = mid + 1;
        else
            right = mid - 1;
    }
    
    return -1;
}
```

### 5. Merge Two Sorted Lists

**Problem:** Merge two sorted linked lists.

**Solution:**

```csharp
public ListNode MergeTwoLists(ListNode list1, ListNode list2)
{
    var dummy = new ListNode(0);
    var current = dummy;
    
    while (list1 != null && list2 != null)
    {
        if (list1.val <= list2.val)
        {
            current.next = list1;
            list1 = list1.next;
        }
        else
        {
            current.next = list2;
            list2 = list2.next;
        }
        current = current.next;
    }
    
    current.next = list1 ?? list2;
    return dummy.next;
}
```

## Practice Problems

1. **Palindrome Check** - Check if a string is a palindrome
2. **Fibonacci Sequence** - Generate Fibonacci numbers
3. **Factorial** - Calculate factorial recursively and iteratively
4. **Array Rotation** - Rotate an array by k positions
5. **Find Maximum** - Find maximum element in array

## Tips for Coding Interviews

1. **Clarify the problem** - Ask questions before coding
2. **Think out loud** - Explain your approach
3. **Start simple** - Get a working solution first
4. **Optimize later** - Improve time/space complexity
5. **Test your code** - Walk through examples
6. **Handle edge cases** - Null, empty, single element

## Further Practice

- [LeetCode](https://leetcode.com/)
- [HackerRank](https://www.hackerrank.com/)
- [CodeSignal](https://codesignal.com/)
