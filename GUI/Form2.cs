using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DAL.Model;

namespace GUI
{
    public partial class frmDKChuyenNganh : Form
    {
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();
        private readonly StudentService studentService = new StudentService();

        public frmDKChuyenNganh()
        {
            InitializeComponent();

            // Gán CellContentClick (Tốt hơn CellClick cho Checkbox)
            this.dgvStudent2.CellContentClick += new DataGridViewCellEventHandler(this.dgvStudent2_CellContentClick);
        }

        private void frmDKChuyenNganh_Load(object sender, EventArgs e)
        {
            try
            {
                cmbFaculty.DataSource = facultyService.GetAll();
                cmbFaculty.DisplayMember = "FacultyName";
                cmbFaculty.ValueMember = "FacultyID";
                cmbFaculty.SelectedIndex = -1;

                dgvStudent2.AutoGenerateColumns = false;

                BinGridView(studentService.GetAllHasNoMajor());
            }
            catch (Exception ex)
            {
                // Vẫn giữ cảnh báo lỗi kết nối App.config
                MessageBox.Show(ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BinGridView(List<DAL.Model.Student> students)
        {
            dgvStudent2.Rows.Clear();
            foreach (var item in students)
            {
                int index = dgvStudent2.Rows.Add();
                dgvStudent2.Rows[index].Cells[1].Value = item.StudentID;
                dgvStudent2.Rows[index].Cells[2].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudent2.Rows[index].Cells[3].Value = item.Faculty.FacultyName;
                dgvStudent2.Rows[index].Cells[4].Value = item.AverageScore + "";
            }
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ngắt liên kết dữ liệu cũ
            cmbMajor.DataSource = null;

            if (cmbFaculty.SelectedValue != null && cmbFaculty.SelectedIndex != -1)
            {
                try
                {
                    if (int.TryParse(cmbFaculty.SelectedValue.ToString(), out int facultyID))
                    {
                        // Sửa lỗi Hiển thị ComboBox: Gán lại các thuộc tính sau khi có DataSource mới
                        cmbMajor.DataSource = majorService.GetAllByFaculty(facultyID);
                        cmbMajor.DisplayMember = "Name";
                        cmbMajor.ValueMember = "MajorID";
                         

                        List<DAL.Model.Student> students = studentService.GetAllHasNoMajor(facultyID);
                        BinGridView(students);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi lọc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Nếu không chọn Khoa, hiển thị tất cả sinh viên chưa có chuyên ngành
                BinGridView(studentService.GetAllHasNoMajor());
            }
        }

        // HÀM MỚI ĐÃ SỬA LỖI CHECKBOX: SỬ DỤNG CellContentClick
        private void dgvStudent2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ xử lý nếu click vào hàng dữ liệu (e.RowIndex >= 0) và Cột 'Chọn' (Cột 0)
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)
            {
                // Bắt buộc DataGridView bắt đầu chế độ chỉnh sửa
                dgvStudent2.CommitEdit(DataGridViewDataErrorContexts.Commit);

                // Sau khi CommitEdit, trạng thái Checkbox sẽ được đảo ngược và ghi nhận.
                // Việc này sửa lỗi DataGridView không phản hồi khi click vào Checkbox.
            }
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            if (cmbMajor.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Chuyên ngành cần đăng ký.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(cmbMajor.SelectedValue.ToString(), out int majorID))
            {
                MessageBox.Show("Lỗi: Mã chuyên ngành không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int count = 0;
            try
            {
                foreach (DataGridViewRow row in dgvStudent2.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells[0].Value is bool isChecked && isChecked)
                    {
                        string studentID = row.Cells[1].Value.ToString();

                        DAL.Model.Student studentToUpdate = studentService.FindById(studentID);
                        if (studentToUpdate != null)
                        {
                            studentToUpdate.MajorID = majorID;
                            studentService.InsertUpdate(studentToUpdate);
                            count++;
                        }
                    }
                }

                if (count > 0)
                {
                    MessageBox.Show($"Đăng ký thành công {count} sinh viên vào Chuyên ngành.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BinGridView(studentService.GetAllHasNoMajor());
                }
                else
                {
                    MessageBox.Show("Không có sinh viên nào được chọn để đăng ký.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}