using BLL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmStudent : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private string avatafilepath = string.Empty;

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            try
            {
                cmbFaculty.DataSource = facultyService.GetAll();
                cmbFaculty.DisplayMember = "FacultyName";
                cmbFaculty.ValueMember = "FacultyID";
                cmbFaculty.SelectedIndex = -1;

                dgvStudent.AutoGenerateColumns = false;

                BinGridView(studentService.GetAll());
            }
            catch (Exception ex)
            {
                // Lỗi này thường là lỗi thiếu chuỗi kết nối (StudentModel) trong App.config
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BinGridView(List<DAL.Model.Student> students)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in students)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.MajorID != null)
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name + "";
            }
        }

        private void LoadAvatar(string StudentID)
        {
            const string avatarFolder = "Images";
            const string defaultAvatar = "DefaultAvatar.png";
            String folderPath = System.IO.Path.Combine(Application.StartupPath, avatarFolder);
            var student = studentService.FindById(StudentID);

            string defaultPath = System.IO.Path.Combine(folderPath, defaultAvatar);

            if (student != null && !string.IsNullOrEmpty(student.Avatar))
            {
                string avatarPath = System.IO.Path.Combine(folderPath, student.Avatar);
                if (System.IO.File.Exists(avatarPath))
                {
                    picAvatar.Image = Image.FromFile(avatarPath);
                }
                else
                {
                    if (System.IO.File.Exists(defaultPath))
                    {
                        picAvatar.Image = Image.FromFile(defaultPath);
                    }
                    else
                    {
                        picAvatar.Image = null;
                    }
                }
            }
            else
            {
                if (System.IO.File.Exists(defaultPath))
                {
                    picAvatar.Image = Image.FromFile(defaultPath);
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
        }

        public string SaveAvatar(string sourceFilePath, string studentID)
        {
            const string ImagesFolderName = "Images";

            try
            {
                if (string.IsNullOrWhiteSpace(sourceFilePath) || string.IsNullOrWhiteSpace(studentID))
                {
                    return string.Empty;
                }

                if (!File.Exists(sourceFilePath))
                {
                    return string.Empty;
                }

                string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targetFileName);

                File.Copy(sourceFilePath, targetFilePath, overwrite: true);

                return targetFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private DAL.Model.Student GetStudentFromForm()
        {
            DAL.Model.Student student = new DAL.Model.Student();

            student.StudentID = txtMSSV.Text;
            student.FullName = txtHoTen.Text;

            if (cmbFaculty.SelectedValue != null)
            {
                student.FacultyID = (int)cmbFaculty.SelectedValue;
            }

            double score;
            if (double.TryParse(txtDTB.Text, out score))
            {
                student.AverageScore = score;
            }

            student.Avatar = SaveAvatar(avatafilepath, student.StudentID);

            return student;
        }

        // HÀM XỬ LÝ SỰ KIỆN THIẾU 1: Add/Update
        private void bntAddorUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                DAL.Model.Student s = GetStudentFromForm();

                if (string.IsNullOrWhiteSpace(s.StudentID) || string.IsNullOrWhiteSpace(s.FullName))
                {
                    MessageBox.Show("Mã sinh viên và Họ tên không được để trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                studentService.InsertUpdate(s);

                MessageBox.Show("Lưu thông tin thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                BinGridView(studentService.GetAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm/cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // HÀM XỬ LÝ SỰ KIỆN THIẾU 2: Remove
        private void bntRemove_Click(object sender, EventArgs e)
        {
            if (dgvStudent.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentID = dgvStudent.SelectedRows[0].Cells[0].Value.ToString();

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {studentID}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    studentService.DeleteById(studentID);

                    MessageBox.Show("Xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    BinGridView(studentService.GetAll());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // HÀM XỬ LÝ SỰ KIỆN THIẾU 3: CellClick
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStudent.Rows.Count - 1)
            {
                return;
            }

            try
            {
                string studentID = dgvStudent.Rows[e.RowIndex].Cells[0].Value.ToString();
                DAL.Model.Student student = studentService.FindById(studentID);

                if (student != null)
                {
                    txtMSSV.Text = student.StudentID;
                    txtHoTen.Text = student.FullName;
                    txtDTB.Text = student.AverageScore.ToString();

                    if (student.FacultyID != null)
                    {
                        cmbFaculty.SelectedValue = student.FacultyID;
                    }
                    else
                    {
                        cmbFaculty.SelectedIndex = -1;
                    }

                    LoadAvatar(student.StudentID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // HÀM XỬ LÝ SỰ KIỆN THIẾU 4: BntAnh (Nút Browse Avatar)
        private void bntAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                avatafilepath = openFileDialog.FileName;
                picAvatar.Image = Image.FromFile(avatafilepath);
            }
        }

        // HÀM XỬ LÝ SỰ KIỆN THIẾU 5: Checkbox lọc Sinh Viên Chưa ĐK CN
        private void ckbChuyenNganh_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                List<DAL.Model.Student> students;

                if (ckbChuyenNganh.Checked)
                {
                    students = studentService.GetAllHasNoMajor();
                }
                else
                {
                    students = studentService.GetAll();
                }

                BinGridView(students);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolbntDK_Click(object sender, EventArgs e)
        {
            frmDKChuyenNganh form2 = new frmDKChuyenNganh();
            form2.ShowDialog();

            BinGridView(studentService.GetAll());
        }

        private void toolbntExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}