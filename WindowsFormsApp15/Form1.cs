
using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp15
{
    public partial class Form1 : Form
    {
        UniversityDBEntities db = new UniversityDBEntities();

        int selectedGradeId = 0;

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            dgvGrades.CellClick += dgvGrades_CellClick;
            cmbStudent.SelectedIndexChanged += cmbStudent_SelectedIndexChanged;

            LoadStudents();
            LoadCourses();
            ShowGrades();
        }
        
        void LoadStudents()
        {
            cmbStudent.DataSource = db.Set<Student>()
                .Select(s => new
                {
                    s.StudentId,
                    FullName = s.FirstName + " " + s.LastName
                }).ToList();

            cmbStudent.DisplayMember = "FullName";
            cmbStudent.ValueMember = "StudentId";
        }

        void LoadCourses()
        {
            cmbCourse.DataSource = db.Set<Cours>().ToList();

            cmbCourse.DisplayMember = "CourseName";
            cmbCourse.ValueMember = "CourseId";
        }

     

        void ShowGrades()
        {
            var grades = db.Set<Grade>().ToList();
            var students = db.Set<Student>().ToList();
            var courses = db.Set<Cours>().ToList();

            var result = grades.Select(g => new
            {
                GradeId = g.GradeId,

                Telebe = students
                    .Where(s => s.StudentId == g.StudentId)
                    .Select(s => s.FirstName + " " + s.LastName)
                    .FirstOrDefault(),

                Fen = courses
                    .Where(c => g.CourseId.HasValue &&
                                c.CourseId == g.CourseId.Value)
                    .Select(c => c.CourseName)
                    .FirstOrDefault(),

                Qiymet = g.Grade1
            }).ToList();

            dgvGrades.DataSource = null;
            dgvGrades.Columns.Clear();
            dgvGrades.AutoGenerateColumns = true;
            dgvGrades.DataSource = result;

            MessageBox.Show("Cedveldeki setir sayi: " + result.Count);
        }



        void ShowAverage()
        {
            if (cmbStudent.SelectedValue == null)
                return;

            int studentId = Convert.ToInt32(cmbStudent.SelectedValue);

            var scores = db.Set<Grade>()
                .Where(g => g.StudentId == studentId && g.Grade1.HasValue)
                .Select(g => g.Grade1.Value)
                .ToList();

            if (scores.Count == 0)
            {
                lblAverage.Text = "Qiymet yoxdur";
            }
            else
            {
                lblAverage.Text = "Orta bal: " + scores.Average().ToString("0.00");
            }
        }

   
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int score;

            if (!int.TryParse(txtScore.Text, out score))
            {
                MessageBox.Show("Qiymeti duzgun daxil edin!");
                return;
            }

            if (score < 0 || score > 100)
            {
                MessageBox.Show("Qiymet 0-100 araliginda olmalidir!");
                return;
            }

            int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
            int courseId = Convert.ToInt32(cmbCourse.SelectedValue);

            Grade grade = new Grade();

            grade.StudentId = studentId;
            grade.CourseId = courseId;
            grade.Grade1 = score;

            db.Set<Grade>().Add(grade);
            db.SaveChanges();

            MessageBox.Show("Qiymet elave edildi!");

            txtScore.Clear();

            ShowGrades();
            ShowAverage();
        }

      
        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedGradeId = Convert.ToInt32(
                dgvGrades.Rows[e.RowIndex].Cells["GradeId"].Value
            );

            var grade = db.Set<Grade>()
                .FirstOrDefault(g => g.GradeId == selectedGradeId);

            if (grade != null)
            {
                cmbStudent.SelectedValue = grade.StudentId;
                cmbCourse.SelectedValue = grade.CourseId;
                txtScore.Text = grade.Grade1.ToString();
            }
        }

   
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedGradeId == 0)
            {
                MessageBox.Show("Evvel cedvelden qiymet secin!");
                return;
            }

            int score;

            if (!int.TryParse(txtScore.Text, out score) ||
                score < 0 || score > 100)
            {
                MessageBox.Show("Qiymet 0-100 araliginda olmalidir!");
                return;
            }

            var grade = db.Set<Grade>()
                .FirstOrDefault(g => g.GradeId == selectedGradeId);

            if (grade != null)
            {
                grade.StudentId = Convert.ToInt32(cmbStudent.SelectedValue);
                grade.CourseId = Convert.ToInt32(cmbCourse.SelectedValue);
                grade.Grade1 = score;

                db.SaveChanges();

                MessageBox.Show("Qiymet yenilendi!");

                selectedGradeId = 0;
                ShowGrades();
                ShowAverage();
            }
        }

      
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGradeId == 0)
            {
                MessageBox.Show("Evvel cedvelden qiymet secin!");
                return;
            }

            var grade = db.Set<Grade>()
                .FirstOrDefault(g => g.GradeId == selectedGradeId);

            if (grade != null)
            {
                db.Set<Grade>().Remove(grade);
                db.SaveChanges();

                MessageBox.Show("Qiymet silindi!");

                selectedGradeId = 0;
                txtScore.Clear();

                ShowGrades();
                ShowAverage();
            }
        }
        private void cmbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowAverage();
        }
    }
}
