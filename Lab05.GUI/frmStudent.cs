using Lab05.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05.BUS;

namespace Lab05.GUI
{
    public partial class frmStudent : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private string avatarFilePath = string.Empty;

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                FillFalcultyCombobox(listFaculties);

                var listStudents = studentService.GetAll();
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Hàm đổ dữ liệu vào ComboBox
        private void FillFalcultyCombobox(List<Faculty> listFaculties)
        {
            cmbFaculty.DataSource = listFaculties;
            cmbFaculty.DisplayMember = "FacultyName"; 
            cmbFaculty.ValueMember = "FacultyID";     
        }

        // Hàm đổ dữ liệu vào Grid
        private void BindGrid(List<Student> listStudents)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudents)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
                if (item.Major != null)
                {
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name;
                }
                else
                {
                    dgvStudent.Rows[index].Cells[4].Value = ""; 
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validate dữ liệu
                if (string.IsNullOrEmpty(txtStudentID.Text) || string.IsNullOrEmpty(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (txtStudentID.Text.Length != 10)
                {
                    MessageBox.Show("Mã số sinh viên phải có 10 kí tự!");
                    return;
                }

                // 2. Lấy hoặc tạo mới sinh viên
                var student = studentService.FindById(txtStudentID.Text) ?? new Student();

                // 3. Gán thông tin
                student.StudentID = txtStudentID.Text;
                student.FullName = txtFullName.Text;
                student.AverageScore = double.Parse(txtAverageScore.Text);
                student.FacultyID = int.Parse(cmbFaculty.SelectedValue.ToString());

                if (chkDangKy.Checked == false)
                {
                    student.MajorID = null;
                }

                // 4. Xử lý ảnh
                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtStudentID.Text);
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        student.Avatar = avatarFileName;
                    }
                }

                // 5. Lưu xuống DB
                studentService.InsertOrUpdate(student);

                MessageBox.Show("Cập nhật thành công!");
                BindGrid(studentService.GetAll());
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void ResetForm()
        {
            txtStudentID.Text = "";
            txtFullName.Text = "";
            txtAverageScore.Text = "";
            picAvatar.Image = null;
            avatarFilePath = string.Empty;
            chkDangKy.Checked = false; // Reset checkbox
            txtStudentID.Focus();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    picAvatar.Image = Image.FromFile(avatarFilePath);
                }
            }
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            try
            {
                // Tạo thư mục Images trong thư mục chạy của chương trình (Debug/bin)
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Lấy đuôi file (.jpg, .png)
                string fileExtension = Path.GetExtension(sourceFilePath);
                // Đặt tên file mới theo Mã Sinh Viên để tránh trùng
                string targetFilePath = Path.Combine(folderPath, studentID + fileExtension);

                // Copy file vào thư mục đích (ghi đè nếu có)
                File.Copy(sourceFilePath, targetFilePath, true);

                return studentID + fileExtension; // Trả về tên file ngắn gọn để lưu DB
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu ảnh: " + ex.Message);
                return null;
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string studentID = dgvStudent.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Lấy thông tin từ Service để đảm bảo chính xác nhất
                var student = studentService.FindById(studentID);
                if (student != null)
                {
                    txtStudentID.Text = student.StudentID;
                    txtFullName.Text = student.FullName;
                    txtAverageScore.Text = student.AverageScore.ToString();
                    cmbFaculty.SelectedValue = student.FacultyID;

                    // --- SỬA LỖI CRASH ---
                    // Kiểm tra xem sinh viên có MajorID hay không để set CheckBox
                    if (student.MajorID != null)
                    {
                        chkDangKy.Checked = true;
                    }
                    else
                    {
                        chkDangKy.Checked = false;
                    }

                    // Load ảnh
                    ShowAvatar(studentID);
                }
            }
        }

        private void ShowAvatar(string studentID)
        {
            var student = studentService.FindById(studentID);
            if (student != null && !string.IsNullOrEmpty(student.Avatar))
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                string avatarPath = Path.Combine(folderPath, student.Avatar);

                if (File.Exists(avatarPath))
                {
                    picAvatar.Image = Image.FromFile(avatarPath);
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
            else
            {
                picAvatar.Image = null;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txtStudentID.Text;
                if (string.IsNullOrEmpty(studentID))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên để xóa!");
                    return;
                }
                var student = studentService.FindById(studentID);
                if (student == null)
                {
                    MessageBox.Show("Sinh viên không tồn tại!");
                    return;
                }
                studentService.Delete(studentID);
                MessageBox.Show("Xóa sinh viên thành công!");
                BindGrid(studentService.GetAll());
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void DKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegister f = new frmRegister();
    f.ShowDialog();
        }
    }
}
