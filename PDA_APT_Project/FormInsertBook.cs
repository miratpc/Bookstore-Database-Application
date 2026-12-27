using PDA_APT_Project.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDA_APT_Project.Entities;

namespace PDA_APT_Project
{
    public partial class FormInsertBook : Form
    {
        public BookRepository BookRepository;

        private readonly Book? _editing;

        // Pass an existing book to edit it; leave it out to add a new one
        public FormInsertBook(BookRepository bookRepository, Book? editing = null)
        {
            InitializeComponent();
            BookRepository = bookRepository;
            _editing = editing;

            Text = editing == null ? "Add Book" : "Edit Book";
            if (editing != null)
            {
                bookNameInput.Text = editing.BookName;
                authorInput.Text = editing.Author;
                priceInput.Text = editing.Price;
                pageNumberInput.Text = editing.PageNumber.ToString();
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (bookNameInput.Text == "")
            {
                MessageBox.Show("Book name cannot be empty");
                return;
            } else if (authorInput.Text == "")
            {
                MessageBox.Show("Author cannot be empty");
                return;
            } else if (priceInput.Text == "")
            {
                MessageBox.Show("Price cannot be empty");
                return;
            }

            if (!int.TryParse(pageNumberInput.Text, out int pageNumber) || pageNumber <= 0)
            {
                MessageBox.Show("Page number must be a positive number");
                return;
            }

            Book book = new Book
            {
                Id = _editing?.Id ?? 0,
                BookName = bookNameInput.Text,
                Author = authorInput.Text,
                Price = priceInput.Text,
                PageNumber = pageNumber
            };
            if (_editing == null)
            {
                BookRepository.Insert(book);
                MessageBox.Show("Book added successfully");
            }
            else
            {
                BookRepository.Update(book);
                MessageBox.Show("Book updated successfully");
            }
            this.Close();

        }
    }
}
