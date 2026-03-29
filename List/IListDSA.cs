namespace DSA.List
{
  // <summary>
  // Defines the interface for all list types
  // </summary>
  // <typeparam name="T">
  // The type of the value being stored. Heterogeneous lists are not allowed.
  // </typeparam>
  interface IListDSA<T>
  {
    // <summary>
    // Tracks how many items are in the list
    // </summary>
    int Count { get; set; }

    // <summary>
    // Adds an item to the end of the list
    // </summary>
    // <param name="item">
    // The value being added.
    // </param>
    public void Add(T item);

    // <summary>
    // Removes all items from the list.
    // Clearing an empty list simply returns an empty list, without throwing exceptions.
    // </summary>
    public void Clear();

    // <summary>
    // Determines whether the list contains a specific value.
    // </summary>
    // <param name="item">
    // The value being checked.
    // </param>
    // <returns>
    // true if the item is found on the list; false otherwise.
    // </returns>
    public bool Contains(T item);

    // <summary>
    // Returns the index where the item exists on the list.
    // </summary>
    // <remark>
    // If an object occurs multiple times in the list, returns the first instance found.
    // </remark>
    // <param name="item">
    // The value being checked.
    // </param>
    // <returns>
    // The 0-based index where the element is. -1 if the element is not found on the list.
    // </returns>
    public int IndexOf(T item);

    // <summary>
    // Inserts an item at the specified index on the list.
    // </summary>
    // <param name="index">
    // The index at which to insert the element. This index is 0-based.
    // </param>
    // <param name="item">
    // The value being inserted.
    // </param>
    public void Insert(int index, T item);

    // <summary>
    // Removes the first occurrence of an item in the list.
    // </summary>
    // <param name="item">
    // The value being checked for removal.
    // </param>
    // <returns>
    // true if the item is removed from the list; false otherwise.
    // </returns>
    public bool Remove(T item);

    // <summary>
    // Removes the first occurrence of an item in the list.
    // </summary>
    // <param name="index">
    // The index at which to remove the element. This index is 0-based.
    // </param>
    // </param>
    // <param name="item">
    // The value being checked for removal.
    // </param>
    public void RemoveAt(int index, T item);

    // <summary>
    // Concatenates another list to end of the list.
    // </summary>
    // <param name="fisrList">
    // Fist list of the new list sequence
    // </param>
    // </param>
    // <param name="secondList">
    // Last list of the new sequence.
    // </param>
    // <returns>
    // A new list with the two list in sequence
    // </returns>
    public IListDSA<T> Concat(IListDSA<T> firstList, IListDSA<T> secondList);

    // <summary>
    // Returns a list with the common elements between two lists.
    // </summary>
    // <param name="fisrList">
    // Fist list of the new list sequence
    // </param>
    // </param>
    // <param name="secondList">
    // Last list of the new sequence.
    // </param>
    // <returns>
    // A new list with the intersection of the two lists. Returns an empty list if there are no common elements between the two lists.
    // </returns>
    public IListDSA<T> Intersect(IListDSA<T> firstList, IListDSA<T> secondList);
  }
}
