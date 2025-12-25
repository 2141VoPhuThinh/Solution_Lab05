using Lab05.BUS;
using Lab05.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmRegister : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                FillFalcultyCombobox(listFaculties);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFaculties)
        {
            cmbFaculty.DataSource = listFaculties;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void FillMajorCombobox(List<Major> listMajors)
        {
            cmbMajor.DataSource = listMajors;
            cmbMajor.DisplayMember = "Name";
            cmbMajor.ValueMember = "MajorID";
        }

        // Sự kiện khi chọn Khoa -> Load Chuyên ngành & Load Sinh viên chưa có chuyên ngành
        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFaculty.SelectedValue != null)
            {
                int facultyID;
                if (int.TryParse(cmbFaculty.SelectedValue.ToString(), out facultyID))
                {
                    // 1. Load Chuyên ngành của khoa đó
                    var listMajors = majorService.GetAllByFaculty(facultyID);
                    FillMajorCombobox(listMajors);

                    // 2. Load Sinh viên thuộc khoa đó mà CHƯA CÓ chuyên ngành
                    var listStudents = studentService.GetAllHasNoMajor(facultyID);
                    BindGrid(listStudents);
                }
            }
        }

        private void BindGrid(List<Student> listStudents)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudents)
            {
                int index = dgvStudent.Rows.Add();
                // Cells[0] là ô CheckBox, mặc định là false
                dgvStudent.Rows[index].Cells[0].Value = false;
                dgvStudent.Rows[index].Cells[1].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[2].Value = item.FullName;

                // Vì danh sách lấy về không Include Faculty nên ta lấy tên khoa từ ComboBox cho nhanh
                // Hoặc nếu muốn chuẩn thì sửa hàm GetAllHasNoMajor thêm .Include("Faculty")
                dgvStudent.Rows[index].Cells[3].Value = cmbFaculty.Text;

                dgvStudent.Rows[index].Cells[4].Value = item.AverageScore;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMajor.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành cần đăng ký!");
                    return;
                }

                int majorID = int.Parse(cmbMajor.SelectedValue.ToString());
                int count = 0;

                // Duyệt qua từng dòng trong Grid để kiểm tra CheckBox
                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    // Kiểm tra ô CheckBox (Cells[0]) có được tick không
                    bool isChecked = Convert.ToBoolean(row.Cells[0].Value);

                    if (isChecked)
                    {
                        string studentID = row.Cells[1].Value.ToString();

                        // Lấy sinh viên từ DB lên để cập nhật
                        var student = studentService.FindById(studentID);
                        if (student != null)
                        {
                            student.MajorID = majorID; // Gán chuyên ngành mới
                            studentService.InsertOrUpdate(student); // Lưu vào DB
                            count++;
                        }
                    }
                }

                MessageBox.Show($"Đã đăng ký chuyên ngành thành công cho {count} sinh viên!");

                // Load lại danh sách (những SV đã đăng ký sẽ biến mất khỏi bảng này)
                cmbFaculty_SelectedIndexChanged(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}