using DVLD11_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> Handler = OnPersonSelected;
            if (Handler != null)
            {
                Handler(PersonID);
            }
        }

        public ctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
        }

        /*
        خاصية منطقية (boolean) تتحكم في ظهور (Visible) أو إخفاء زر إضافة شخص جديد (btnAddNewPerson).
        عند تعيينها إلى false،يتم إخفاء الزر، مما يمنع المستخدم من الوصول إلى وظيفة إضافة شخص جديد 
        مباشرة من هذا العنصر.
         */
        private bool _ShowAddNew = true;

        public bool ShowAddNew
        {
            get { return _ShowAddNew; }
            set
            {
                _ShowAddNew = value;
                btnAddNewPerson.Visible = _ShowAddNew;
            }
        }

        /*
        خاصية منطقية (boolean) تتحكم في تفعيل أو تعطيل مجموعة التصفية (gbFilters)بالكامل. عند 
        تعيينها إلى false،تصبح حقول التصفية وزر البحث غير متاحة للمستخدم. تُستخدم هذه الخاصية في 
        الحالات التي يتم فيها عرض معلومات شخص محدد برمجيًا دون السماح للمستخدم بالبحث
         */
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        private int _PersonID;

        public int PersonID
        {
            //يستخرج الآي دي للكنترول الداخلي ثم الى الفورم الأب ثم للخارج للواجهة التي تستخدمه
            get { return ctrPersonCard1.PersonID; }
        }

        public clsPeopleB SelectedPersonInfo
        {
            //يستخرج الاوبجكت للكنترول ثم للفورم ثم للخارج للواجهة التي تستخدمه
            get { return ctrPersonCard1.SelectedPersonInfo; }
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtbFilterValue.Text = PersonID.ToString();
            FindNow();
        }

        public void FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "Person ID":
                    ctrPersonCard1.LoadPersonInfo(int.Parse(txtbFilterValue.Text));
                    break;

                case "National No.":
                    ctrPersonCard1.LoadPersonInfo(txtbFilterValue.Text);
                    break;

                default:
                    break;
            }
            /*
            OnPersonSelected != null: هذه ليست مجرد عملية فحص، بل هي آلية حماية حاسمة. معناها، "هل هناك أي شخص (نموذج أو كود آخر) قام بالاشتراك ويستمع حاليًا لهذا الحدث؟". إذا حاولنا إطلاق حدث لا يوجد له أي مشتركين (null)، سيتسبب ذلك في حدوث خطأ NullReferenceExceptionالذي يؤدي إلى انهيار التطبيق. هذا السطر هو درس قيم في البرمجة الدفاعية (Defensive Programming).
            FilterEnabled: هذا الشرط يربط إطلاق الحدث بسياق استخدام محدد. في بعض الحالات، قد نقوم بتحميل بيانات شخص في الكنترول برمجيًا مع تعطيل واجهة الفلترة للمستخدم. هذا الشرط يضمن أن الحدث لا يتم إطلاقه إلا عندما يقوم المستخدم بشكل فعلي بعملية بحث عبر الفلاتر المفعّلة، وليس عند تحميل البيانات بشكل تلقائي.
            */
            //Rise the event with a parameter of the selected person ID
            if (OnPersonSelected != null && FilterEnabled)
                OnPersonSelected(ctrPersonCard1.PersonID);
            /*
             النتيجة: أصبح النموذج الرئيسي الآن قادرًا على "الاستماع" لحدث 
            OnPersonSelected،
            وعندما يحدث، يستقبل 
            PersonID
            ويمكنه استخدامه لتنفيذ أي منطق برمجي يريده، مثل حفظه أو استخدامه في عمليات أخرى.
             */
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, Put the mouse over the red icon", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FindNow();
        }

        private void ctrlPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtbFilterValue.Focus();
        }

        private void txtbFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbFilterValue.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFilterValue, "This field is requerd!");
            }
            else
            {
                errorProvider1.SetError(txtbFilterValue, null);
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditInfoPerson frm = new frmAddEditInfoPerson();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }
        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtbFilterValue.Text = PersonID.ToString();
            //Reload the person info after adding a new person
            ctrPersonCard1.LoadPersonInfo(PersonID);
        }
        public void FilterFocus()
        {
            txtbFilterValue.Focus();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Check if Enter key is pressed (Character code 13)
            if (e.KeyChar == (char)13)
            {
                btnSearch.PerformClick();
            }

            if (cbFilterBy.Text == "Person ID")
            {
                // Allow only digits and control characters (like backspace)
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // Ignore the input
                }
            }
        }
    }
}
