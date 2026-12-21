using System;

namespace StudentManagementSystem.Control
{
    /// <summary>
    /// Interface for all UserControls that should be searchable using the
    /// Sidebar Search in MainForm. When a control implements this interface,
    /// it automatically receives search text from the sidebar whenever the
    /// user types.
    /// </summary>
    public interface ISearchableControl
    {
        /// <summary>
        /// Called by MainForm when the user types in the sidebar search box.
        /// The control decides how to filter its data.
        /// </summary>
        /// <param name="searchText">The text typed by the user (untrimmed, non-null).</param>
        void ApplySearch(string searchText);

        /// <summary>
        /// Called by MainForm when the search box is cleared
        /// to restore the control to its normal full list view.
        /// </summary>
        void ClearSearch();
    }
}