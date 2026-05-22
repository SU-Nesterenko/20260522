using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job
{
    public partial class EmployerFormUnit : Form
    {
        bool is_new = false;
        public EmployerFormUnit()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void EmployerFormUnit_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dbDataSet.Employers". При необходимости она может быть перемещена или удалена.
            this.employersTableAdapter.Fill(this.dbDataSet.Employers);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.bindingSource.EndEdit();
            this.employersTableAdapter.Update(this.dbDataSet.Employers);

            this.employersTableAdapter.Fill(this.dbDataSet.Employers);



            /*try
            {
                this.vacanciesTableAdapter.FillByEmployerID(
                    this.dbDataSet.Vacancies,
                    Convert.ToInt32(this.tb_ID.Text)
                );
            }catch(Exception ex) { }*/

            //Получение ID активного работодателя
            int item_id;

            if (!is_new)
            {
                this.bindingSource_vacancies.EndEdit();

                //Сохранение вакансий
                this.vacanciesTableAdapter.Update(this.dbDataSet.Vacancies);

                //Обновление данных в DataGridView

                /*var row = ((DataRowView)this.bindingSource.Current).Row;
                var column = dbDataSet.Employers.Columns["Id"];
                item_id = Convert.ToInt32(row[column]);
               
                this.vacanciesTableAdapter.FillByEmployerID(
                        this.dbDataSet.Vacancies,
                        item_id
                    );*/
            }

            if (is_new) { 
                is_new = false;

                //Выбрать последний элемент
                this.bindingSource.Position = this.bindingSource.Count;

                this.dgv_Vacancies.Visible = true;
                this.lb_warning.Visible = false;

                //Получение ID активного работодателя
                //int item_id;

                //без использования вспомогательного элемента управления
                var row = ((DataRowView)this.bindingSource.Current).Row;
                var column = dbDataSet.Employers.Columns["Id"];
                item_id = Convert.ToInt32(row[column]);

                this.vacanciesTableAdapter.FillByEmployerID(
                        this.dbDataSet.Vacancies,
                        item_id
                    );
            }
        }

        private void EmployerFormUnit_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.vacanciesTableAdapter.Update(this.dbDataSet.Vacancies);
        }

        private void bindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (is_new) return;

            //Получение ID активного работодателя
            int item_id;

            if (this.bindingSource.Current == null) return;
            
            //без использования вспомогательного элемента управления
            var row = ((DataRowView)this.bindingSource.Current).Row;
            var column = dbDataSet.Employers.Columns["Id"];
            item_id = Convert.ToInt32(row[column]);

            this.vacanciesTableAdapter.FillByEmployerID(
                    this.dbDataSet.Vacancies,
                    item_id
                );
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.vacanciesTableAdapter.Update(this.dbDataSet.Vacancies);
        }

        //На bindingNavigator была нажата кнопка "Добавить"
        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            is_new = true;
            this.groupBox1.Visible = false;
            this.lb_warning.Visible = true;
        }

        private void bindingSource_vacancies_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (this.bindingSource_vacancies.Count == 0) return;

            //Получение ID активного работодателя
            int employer_id;

            //без использования вспомогательного элемента управления
            var row = ((DataRowView)this.bindingSource.Current).Row;
            var column = dbDataSet.Employers.Columns["Id"];
            employer_id = Convert.ToInt32(row[column]);            
            
            //this.bindingSource_vacancies.EndEdit();

            //без использования вспомогательного элемента управления
            var row2 = ((DataRowView)this.bindingSource_vacancies.Current).Row;
            var column2 = dbDataSet.Vacancies.Columns["EmployerID"];
            row2[column2]=employer_id;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int current_id=0;

            this.bindingSource.EndEdit();

            if (!is_new)
            {
                //Получение id выбранного для редактирования работодателя
                current_id = GetCurrentEmployerID();
            }

            //Сохранение работодателя
            this.employersTableAdapter.Update(this.dbDataSet.Employers);

            if (!is_new)
            {
                //Сохранение вакансий работодателя
                this.vacanciesTableAdapter.Update(this.dbDataSet.Vacancies);
            }

            //Подгрузка из базы данных обновлённых данных

            //работодателя
            this.employersTableAdapter.Fill(this.dbDataSet.Employers);

            if (!is_new)
            {
                //вакансий
                this.vacanciesTableAdapter.Fill(this.dbDataSet.Vacancies);
            }
            

            if(is_new)
            {
                //Отобразить таблицу вакансий
                this.groupBox1.Visible = true;
                this.lb_warning.Visible = false;

                //Активировать последнего работодателя в списке
                this.bindingSource.Position = this.bindingSource.Count;
            }
            else
            {
                //Активировать работодателя (открыть его страницу)
                int pos = this.bindingSource.Find("id", current_id);
                this.bindingSource.Position = pos;
            }

            is_new = false;
        }

        int GetCurrentEmployerID()
        {
            //Получение ID активного работодателя
            var row = ((DataRowView)this.bindingSource.Current).Row;
            var column = dbDataSet.Employers.Columns["Id"];
            return Convert.ToInt32(row[column]);
        }

        int GetCurrentVacancyID()
        {
            //Получение ID активного работодателя
            var row = ((DataRowView)this.bindingSource_vacancies.Current).Row;
            var column = dbDataSet.Vacancies.Columns["Id"];
            return Convert.ToInt32(row[column]);
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            VacancyFormUnit vfu = new VacancyFormUnit();
            vfu.LoadItem(GetCurrentVacancyID());
            
            if (vfu.ShowDialog() == DialogResult.OK)
            {
                //Обновление данных в табличной части
                bindingSource_CurrentChanged(null,null);
                //this.vacanciesTableAdapter.Fill(this.dbDataSet.Vacancies);
            }

            //dgv_Vacancies.Columns[0].Visible = false;
        }

        private void bindingNavigatorAddNewItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
