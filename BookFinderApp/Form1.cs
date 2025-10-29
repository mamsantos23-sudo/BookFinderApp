using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace BookFinderApp
{
    public partial class Form1 : Form
    {
        // ========== GLOBAL VARIABLES ==========
        // Main list that stores the library's book titles
        private List<string> library = new List<string>();

        // List for sorted books (separate from library)
        private List<string> sortedBooks = new List<string>();

        // Case-insensitive comparer for sorting and searching
        private StringComparer comparer = StringComparer.InvariantCultureIgnoreCase;

        public Form1()
        {
            InitializeComponent();
        }

        // ========== FORM LOAD EVENT ==========
        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize the library with sample data
            library = new List<string>
            {
                "The Alchemist",
                "Harry Potter",
                "Pride and Prejudice",
                "The Hobbit",
                "Animal Farm",
                "Hes Into Her",
                "Little Red Riding Hood",
                "Peter Pan",
                "Alice in Wonderland",
                "Encyclopedia",
                "The Fault in Our Stars",
                "Humpty Dumpty",
                "Atomic Habits",
                "No Strings Attached",
                "The summer I turned pretty",
                "Taming the Waves"
            };

            // Display the initial library list in the ListBox
            RefreshLibraryList();

            // Disable Find button until sorting is done
            btnFind.Enabled = false;
        }

        // ========== HELPER METHOD ==========
        // Refreshes the library book list on the UI
        private void RefreshLibraryList()
        {
            listLibraryBooks.Items.Clear();
            foreach (string title in library)
            {
                listLibraryBooks.Items.Add(title);
            }
        }

        // ========== ADD BOOK ==========
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string newBook = txtSearch.Text.Trim();

            // Validate user input
            if (string.IsNullOrEmpty(newBook))
            {
                MessageBox.Show("Please enter a book title.", "Input Required");
                return;
            }

            // Add book to library
            library.Add(newBook);
            RefreshLibraryList();

            // Clear previous outputs
            txtSearch.Clear();
            txtTime.Clear();
            lblResult.Text = "Result:";
            listSortedBooks.Items.Clear();

            // Disable find button until sorted again
            btnFind.Enabled = false;

            MessageBox.Show($"\"{newBook}\" added to the library.", "Book Added");
        }

        // ========== SORT BOOKS (TIMSORT - via OrderBy) ==========
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (library.Count == 0)
            {
                MessageBox.Show("No books available to sort.", "Error");
                return;
            }

            // Use LINQ OrderBy (uses Timsort internally in .NET)
            sortedBooks = library.OrderBy(b => b, comparer).ToList();

            // Display sorted list
            listSortedBooks.Items.Clear();
            foreach (string title in sortedBooks)
            {
                listSortedBooks.Items.Add(title);
            }

            MessageBox.Show("Books sorted alphabetically!", "Sorted Successfully");
            btnFind.Enabled = true;
        }

        // ========== FIND BOOK (BINARY SEARCH) ==========
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (sortedBooks.Count == 0)
            {
                MessageBox.Show("Please sort the books first.", "Error");
                return;
            }

            string target = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(target))
            {
                MessageBox.Show("Please enter a book title to search.", "Input Required");
                return;
            }

            // Measure the search time
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // Perform binary search
            int index = BinarySearchFirstOccurrence(sortedBooks, target, comparer);

            stopwatch.Stop();

            // Display the elapsed search time
            txtTime.Text = $"{stopwatch.Elapsed.TotalSeconds:F4} seconds";

            // Display results
            if (index >= 0)
            {
                lblResult.Text = $"✅ \"{target}\" found at position {index + 1}";
                listSortedBooks.SelectedIndex = index; // highlight found item
            }
            else
            {
                lblResult.Text = $"❌ \"{target}\" not found in the library.";
                listSortedBooks.ClearSelected();
            }
        }

        // ========== CLEAR BUTTON ==========
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtTime.Clear();
            lblResult.Text = "Result:";
            listSortedBooks.Items.Clear();
            btnFind.Enabled = false;
        }

        // ========== EXPLICIT BINARY SEARCH FUNCTION ==========
        // This version finds the FIRST occurrence of a book if duplicates exist.
        private int BinarySearchFirstOccurrence(List<string> list, string target, StringComparer cmp)
        {
            int low = 0;
            int high = list.Count - 1;
            int result = -1; // store first found position

            while (low <= high)
            {
                int mid = (low + high) / 2;
                int comparison = cmp.Compare(list[mid], target);

                if (comparison == 0)
                {
                    // Book found — record the position, but keep searching to the left
                    result = mid;
                    high = mid - 1;
                }
                else if (comparison < 0)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return result; // -1 if not found
            // test change to trigger commit

        }
    }
}
