using Ces.WinForm.UI.Infrastructure;
using System.ComponentModel;

namespace Ces.WinForm.UI.CesComboBox
{
    [DefaultEvent(nameof(CesSelectedItemChanged))]
    [ToolboxItem(true)]
    public partial class CesComboBox : Infrastructure.CesControlBase
    {
        public CesComboBox()
        {
            InitializeComponent();
            ChildContainer = pnlContainer;
            SetOptionButtonVisibility();
        }

        public event EventHandler<Events.CesSelectionChangeEvent> CesSelectedItemChanged;
        public event EventHandler<Events.CesReloadDataEvent> CesLoadClicked;
        public event EventHandler<Events.CesAddItemEvent> CesAddItemClicked;
        public event EventHandler<Events.CesEditItemEvent> CesEditItemClicked;

        #region Properties

        private Ces.WinForm.UI.CesComboBox.CesComboBoxPopup frmPopup;
        private Ces.WinForm.UI.CesComboBox.CesComboBoxMultiColumnPopup frmPopupMultiColumn;
        private Color currentBorderColor;

        //private RightToLeft cesRightToLeft { get; set; } = RightToLeft.No;
        //[System.ComponentModel.Category("CesComboBox")]
        //public RightToLeft CesRightToLeft
        //{
        //    get { return cesRightToLeft; }
        //    set
        //    {
        //        this.SuspendLayout();

        //        cesRightToLeft = value;
        //        RightToLeft = value;
        //        txtSelectedItem.RightToLeft = value;

        //        if (value == RightToLeft.Yes)
        //        {
        //            pnlButtonContainer.Dock = DockStyle.Left;
        //            btnEditItem.BringToFront();
        //            btnClear.BringToFront();
        //            btnReloadData.BringToFront();
        //            btnAddItem.BringToFront();
        //            btnOpen.BringToFront();
        //        }
        //        else if (value == RightToLeft.No)
        //        {
        //            pnlButtonContainer.Dock = DockStyle.Right;
        //            btnEditItem.BringToFront();
        //            btnClear.BringToFront();
        //            btnReloadData.BringToFront();
        //            btnAddItem.BringToFront();
        //            btnOpen.BringToFront();
        //        }

        //        SetOptionButtonVisibility();
        //        this.ResumeLayout(true);
        //    }
        //}

        private bool cesLock { get; set; }
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesLock
        {
            get { return cesLock; }
            set
            {
                cesLock = value;
                this.txtSelectedItem.ReadOnly = value;
                this.btnOpen.Enabled = !value;
            }
        }

        private bool cesMultiColumnMode { get; set; }
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesMultiColumnMode
        {
            get { return cesMultiColumnMode; }
            set
            {
                cesMultiColumnMode = value;
                SetDataSource(CesDataSource);
            }
        }

        private HorizontalAlignment cesTextAlignment { get; set; } = HorizontalAlignment.Left;
        [System.ComponentModel.Category("CesComboBox")]
        public HorizontalAlignment CesTextAlignment
        {
            get { return cesTextAlignment; }
            set
            {
                cesTextAlignment = value;
                txtSelectedItem.TextAlign = value;
            }
        }

        private int cesItemHeight = 30;
        [System.ComponentModel.Category("CesComboBox")]
        public int CesItemHeight
        {
            get { return cesItemHeight; }
            set { cesItemHeight = value; }
        }

        private Color cesIndicatorColor { get; set; } = Color.DodgerBlue;
        [System.ComponentModel.Category("CesComboBox")]
        public Color CesIndicatorColor
        {
            get { return cesIndicatorColor; }
            set { cesIndicatorColor = value; }
        }

        private int cesImageWidth = 24;
        [System.ComponentModel.Category("CesComboBox")]
        public int CesImageWidth
        {
            get { return cesImageWidth; }
            set { cesImageWidth = value; }
        }

        private bool cesShowIndicator = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowIndicator
        {
            get { return cesShowIndicator; }
            set { cesShowIndicator = value; }
        }

        private bool cesShowImage;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowImage
        {
            get { return cesShowImage; }
            set { cesShowImage = value; }
        }

        private bool cesAlignToRight = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesAlignToRight
        {
            get { return cesAlignToRight; }
            set { cesAlignToRight = value; }
        }

        private Size cesPopupSize = new Size(350, 400);
        [System.ComponentModel.Category("CesComboBox")]
        public Size CesPopupSize
        {
            get { return cesPopupSize; }
            set { cesPopupSize = value; }
        }

        private bool cesShowSearchBox { get; set; } = true;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowSearchBox
        {
            get { return cesShowSearchBox; }
            set
            {
                cesShowSearchBox = value;
            }
        }

        private bool cesShowStatusBar { get; set; } = true;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowStatusBar
        {
            get { return cesShowStatusBar; }
            set
            {
                cesShowStatusBar = value;
            }
        }

        private object? cesSelectedValue;
        /// <summary>
        /// This property Get/Set type of selected item
        /// </summary>
        [Browsable(false)]
        public object? CesSelectedValue
        {
            get { return cesSelectedValue; }
            set { cesSelectedValue = value; }
        }

        private object? cesSelectedItem { get; set; }
        /// <summary>
        /// یک نوع را از لیست داده ها انتخاب و یا بر میگرداند
        /// </summary>
        [System.ComponentModel.Category("CesComboBox")]
        [System.ComponentModel.Browsable(false)]
        public object? CesSelectedItem
        {
            get { return cesSelectedItem; }
            set
            {
                cesSelectedItem = value;

                if (CesMultiColumnMode)
                {
                    CesSelectedValue =
                        value == null ?
                        null :
                        ((DataGridViewRow)value).Cells[CesValueMember].Value;

                    txtSelectedItem.Text =
                        value == null ?
                        string.Empty :
                        ((DataGridViewRow)value).Cells[CesDisplayMember].Value.ToString();
                }
                else
                {
                    CesSelectedValue =
                         value == null ?
                         null :
                         value?.GetType().GetProperty(CesValueMember)?.GetValue(value);

                    txtSelectedItem.Text =
                        value == null ?
                        string.Empty :
                        value?.GetType().GetProperty(CesDisplayMember)?.GetValue(value)?.ToString();
                }

                if (!CesStopSelectedItemChangedEvent && CesSelectedItemChanged != null)
                    CesSelectedItemChanged(this, new UI.CesComboBox.Events.CesSelectionChangeEvent { Item = value });
            }
        }

        /// <summary>
        /// After loading data,automatically select previous item
        /// </summary>
        private bool cesKeepPreviousSelection = true;
        [System.ComponentModel.Category("Ces TextBox")]
        [System.ComponentModel.Description("After loading data, automatically select previous item")]
        public bool CesKeepPreviousSelection
        {
            get
            {
                return cesKeepPreviousSelection;
            }
            set
            {
                cesKeepPreviousSelection = value;

                if (value)
                    cesSelectFirstItem = false;
            }
        }

        private bool cesSelectFirstItemIfPreviousWasNull = true;
        [System.ComponentModel.Category("Ces TextBox")]
        [System.ComponentModel.Description("After loading data, automatically select first item if previous value was null")]
        public bool CesSelectFirstItemIfPreviousWasNull
        {
            get
            {
                return cesSelectFirstItemIfPreviousWasNull;
            }
            set
            {
                cesSelectFirstItemIfPreviousWasNull = value;

                if (value)
                    cesSelectFirstItem = false;
            }
        }

        private bool cesSelectFirstItem = false;
        [System.ComponentModel.Category("Ces TextBox")]
        [System.ComponentModel.Description("After loading data, automatically select first item")]
        public bool CesSelectFirstItem
        {
            get
            {
                return cesSelectFirstItem;
            }
            set
            {
                cesSelectFirstItem = value;

                if (value)
                {
                    cesKeepPreviousSelection = false;
                    cesSelectFirstItemIfPreviousWasNull = false;
                }
            }
        }

        private bool cesAdjustPopupToParentWidth = true;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesAdjustPopupToParentWidth
        {
            get { return cesAdjustPopupToParentWidth; }
            set { cesAdjustPopupToParentWidth = value; }
        }

        private bool cesShowClearButton = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowClearButton
        {
            get { return cesShowClearButton; }
            set
            {
                cesShowClearButton = value;
                SetOptionButtonVisibility();
            }
        }

        private bool cesShowAddItemButton = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowAddItemButton
        {
            get { return cesShowAddItemButton; }
            set
            {
                cesShowAddItemButton = value;
                SetOptionButtonVisibility();
            }
        }

        private bool cesShowEditItemButton = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowEditItemButton
        {
            get { return cesShowEditItemButton; }
            set
            {
                cesShowEditItemButton = value;
                SetOptionButtonVisibility();
            }
        }

        private bool cesShowLoadButton = false;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesShowLoadButton
        {
            get { return cesShowLoadButton; }
            set
            {
                cesShowLoadButton = value;
                SetOptionButtonVisibility();
            }
        }

        private string cesValueMember { get; set; }
        /// <summary>
        /// برای آیتم‌هایی که به عنوان داده به کنترل تخصیص داده شده اند 
        /// می‌بایست ستونی که شناسه و یا کلید اصلی است را معرفی کرد
        /// </summary>
        [System.ComponentModel.Category("CesComboBox")]
        public string CesValueMember
        {
            get { return cesValueMember; }
            set
            {
                cesValueMember = value;
            }
        }

        private string cesDisplayMember { get; set; }
        /// <summary>
        /// این ویژگی نام ستونی که باید مقدار آن در کمبو باکس
        /// نمایش داده شود را مشخص می‌کند
        /// </summary>
        [System.ComponentModel.Category("CesComboBox")]
        public string CesDisplayMember
        {
            get { return cesDisplayMember; }
            set
            {
                cesDisplayMember = value;
            }
        }

        private string cesImageMember { get; set; }
        /// <summary>
        /// این ویژگی نام ستونی که باید تصویر آن در کمبو باکس
        /// نمایش داده شود را مشخص می‌کند
        /// </summary>
        [System.ComponentModel.Category("CesComboBox")]
        public string CesImageMember
        {
            get { return cesImageMember; }
            set
            {
                cesImageMember = value;
            }
        }

        private IEnumerable<object>? cesDataSource;
        [Browsable(false)]
        [System.ComponentModel.Category("CesComboBox")]
        public IEnumerable<object>? CesDataSource
        {
            get { return cesDataSource; }
            set
            {
                SetDataSource(value);
            }
        }

        private void SetDataSource(IEnumerable<object>? value)
        {
            cesDataSource = value;
            ReadyPopup();

            //اگر انتخاب آخرین آیتم فعال باشد، برنامه آیتم قبلی را مجدد انتخاب خواهد کرد
            if (CesKeepPreviousSelection)
            {
                if (CesSelectedItem == null)
                    return;

                var propertyInfo = CesSelectedItem?.GetType().GetProperty(CesValueMember);
                GoToValueMember(propertyInfo?.GetValue(CesSelectedItem));
                return;
            }

            //اگر انتخاب اولین آیتم فعال باشد یا آنکه انتخاب قبلی فعال باشد و شرطی دومش
            //اینکه مقدار قبلی هنوز در اولین بارگذاری تعیین نشده است باید اولین آیتم
            //را در حالت انتخا قرار دهد.
            if (CesSelectFirstItem && value != null)
            {
                CesSelectedItem = value.FirstOrDefault();
                return;
            }

            //اگر انتخاب قبلی و یا گزینه اول فعال نبود باید مقدار
            //انتخابی برابر نال باشد چون ممکن است ازقبل در کمبو
            //آیتمی انتخاب شده باشد و با بارگذاری جدید بایدازبین
            //برود و کاربر گزینه جدید انتخاب کند
            CesSelectedItem = null;
        }

        private bool cesLoadingMode;
        /// <summary>
        /// اگر مقدار این ویژگی برابر 1 باشد دکمه های تعبیه شده در کنترل
        /// تا پایان عملیات غیرفعال می شوند و کاربر عبارت Loading... را خواهد دید
        /// </summary>
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesLoadingMode
        {
            get
            {
                return cesLoadingMode;
            }
            set
            {
                cesLoadingMode = value;
                SetLoadingMode();
            }
        }

        private bool cesDropDownOnFocus;
        [System.ComponentModel.Category("CesComboBox")]
        public bool CesDropDownOnFocus
        {
            get
            {
                return cesDropDownOnFocus;
            }
            set
            {
                cesDropDownOnFocus = value;
            }
        }

        private bool cesStopSelectedItemChangedEvent { get; set; }
        [System.ComponentModel.Category("CesComboBox")]
        /// <summary>
        /// گاها لازم است پس از انتخاب یک آیتم رویدادی که تغییر آیتم انتخاب شده را
        ///  اعلام میکند را متوقف کنیم. این موضوع ممکن است بدلیل بررسی‌های اضافه توسط
        ///  کاربر باشد باید به کاربراجازه داد در زمان مناسب رویداد فعال شود
        /// </summary>
        public bool CesStopSelectedItemChangedEvent
        {
            get { return cesStopSelectedItemChangedEvent; }
            set
            {
                cesStopSelectedItemChangedEvent = value;

                //اگر مقدار برابر 0 باشد باید رویداد فعال شود
                if (!value)
                    if (CesSelectedItemChanged != null)
                        CesSelectedItemChanged.Invoke(this, new UI.CesComboBox.Events.CesSelectionChangeEvent { Item = CesSelectedItem });
            }
        }

        private Infrastructure.ThemeEnum cesTheme { get; set; }
            = Infrastructure.ThemeEnum.White;
        [Category("CesTextBox")]
        public Infrastructure.ThemeEnum CesTheme
        {
            get { return cesTheme; }
            set
            {
                cesTheme = value;
                SetTheme();
            }
        }

        #endregion Properties

        #region Custom Methods

        private void SetTheme()
        {
            if (this.CesTheme == Infrastructure.ThemeEnum.None)
                ThemeNone();
            else if (this.CesTheme == Infrastructure.ThemeEnum.White)
                ThemeWhite();
            else if (this.CesTheme == Infrastructure.ThemeEnum.Dark)
                ThemeDark();
        }

        private void ThemeNone()
        {
            btnOpen.Image = Properties.Resources.CesComboBoxDropDown;
            btnAddItem.Image = Properties.Resources.CesComboBoxAddItem;
            btnEditItem.Image = Properties.Resources.CesComboBoxEditItem;
            btnReloadData.Image = Properties.Resources.CesComboBoxReloadData;
            btnClear.Image = Properties.Resources.CesComboBoxClear;
        }

        private void ThemeWhite()
        {
            this.BackColor = Color.White;
            this.CesBackColor = Color.White;
            this.CesBorderColor = Color.FromName(nameof(System.Drawing.KnownColor.ActiveCaption));
            this.txtSelectedItem.BackColor = Color.White;
            this.txtSelectedItem.ForeColor = Color.Black;
            this.lblEnable.BackColor = Color.White;
            this.lblEnable.ForeColor = Color.Black;
            this.lblLoading.BackColor = Color.White;
            this.lblLoading.ForeColor = Color.Black;
            this.pnlContainer.BackColor = Color.White;
            this.CesTitleTextColor = Color.White;
            this.CesFocusColor = Color.White;

            btnOpen.Image = Properties.Resources.CesComboBoxDropDown;
            btnAddItem.Image = Properties.Resources.CesComboBoxAddItem;
            btnEditItem.Image = Properties.Resources.CesComboBoxEditItem;
            btnReloadData.Image = Properties.Resources.CesComboBoxReloadData;
            btnClear.Image = Properties.Resources.CesComboBoxClear;
        }

        private void ThemeDark()
        {
            this.BackColor = Color.FromArgb(64, 64, 64);
            this.CesBackColor = Color.FromArgb(64, 64, 64);
            this.CesBorderColor = Color.FromArgb(90, 90, 90);
            this.txtSelectedItem.BackColor = Color.FromArgb(64, 64, 64);
            this.txtSelectedItem.ForeColor = Color.Silver;
            this.lblEnable.BackColor = Color.FromArgb(64, 64, 64);
            this.lblEnable.ForeColor = Color.Silver;
            this.lblLoading.BackColor = Color.FromArgb(64, 64, 64);
            this.lblLoading.ForeColor = Color.Silver;
            this.pnlContainer.BackColor = Color.FromArgb(90, 90, 90);
            this.CesTitleTextColor = Color.Silver;
            this.CesFocusColor = Color.FromArgb(64, 64, 64);

            btnOpen.Image = Properties.Resources.CesComboBoxDropDownDark;
            btnAddItem.Image = Properties.Resources.CesComboBoxAddItemDark;
            btnEditItem.Image = Properties.Resources.CesComboBoxEditItemDark;
            btnReloadData.Image = Properties.Resources.CesComboBoxReloadDataDark;
            btnClear.Image = Properties.Resources.CesComboBoxClearDark;
        }

        private void SetOptionButtonVisibility()
        {
            this.btnClear.Visible = CesShowClearButton;
            this.btnAddItem.Visible = CesShowAddItemButton;
            this.btnEditItem.Visible = CesShowEditItemButton;
            this.btnReloadData.Visible = CesShowLoadButton;

            SetTextBoxWidth();
        }

        private void InitializePopup()
        {
            if (CesMultiColumnMode)
            {
                frmPopupMultiColumn = new CesComboBoxMultiColumnPopup();
                frmPopupMultiColumn.Deactivate += new EventHandler(frmDeactivated);
                frmPopupMultiColumn.CesSelectedItemChanged += new EventHandler<Ces.WinForm.UI.CesComboBox.Events.CesSelectionChangeEvent>(SelectedItemChanged);
                frmPopupMultiColumn.TopMost = true;
            }
            else
            {
                frmPopup = new CesComboBoxPopup();
                frmPopup.Deactivate += new EventHandler(frmDeactivated);
                frmPopup.CesSelectedItemChanged += new EventHandler<CesListBox.Events.CesSelectionChangeEvent>(SelectedItemChanged);
                frmPopup.TopMost = true;
            }
        }

        private void ReadyPopup()
        {
            InitializePopup();

            if (CesDataSource == null)
            {
                if (CesMultiColumnMode)
                    frmPopupMultiColumn.dgv.CesDataSource = CesDataSource;
                else
                    frmPopup.lb.CesDataSource(CesDataSource);

                CesSelectedItem = null;
                return;
            }

            if (CesMultiColumnMode)
            {
                frmPopupMultiColumn.SuspendLayout();
                frmPopupMultiColumn.PopupLocation(this, CesAdjustPopupToParentWidth, CesPopupSize, CesAlignToRight);
                frmPopupMultiColumn.CesBorderColor = CesBorderColor;
                //frmPopupMultiColumn.dgv.CesDisplayMember = CesDisplayMember;
                //frmPopupMultiColumn.dgv.CesValueMember = CesValueMember;
                //frmPopupMultiColumn.dgv.CesImageMember = CesImageMember;
                //frmPopupMultiColumn.dgv.CesShowStatusBar = CesShowStatusBar;
                frmPopupMultiColumn.pnlSeachBox.Visible = CesShowSearchBox;
                //frmPopupMultiColumn.dgv.CesShowImage = CesShowImage;
                //frmPopupMultiColumn.dgv.CesMultiSelect = false;
                //frmPopupMultiColumn.dgv.CesItemHeight = CesItemHeight;
                //frmPopupMultiColumn.dgv.CesShowIndicator = CesShowIndicator;
                //frmPopupMultiColumn.dgv.CesIndicatorColor = CesIndicatorColor;
                frmPopupMultiColumn.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                frmPopupMultiColumn.dgv.BorderStyle = BorderStyle.None;
                frmPopupMultiColumn.dgv.RightToLeft = RightToLeft;
                frmPopupMultiColumn.CesDisplayMember = CesDisplayMember;
                frmPopupMultiColumn.dgv.CesDataSource = CesDataSource;
                frmPopupMultiColumn.ResumeLayout(true);
            }
            else
            {
                frmPopup.SuspendLayout();
                frmPopup.PopupLocation(this, CesAdjustPopupToParentWidth, CesPopupSize, CesAlignToRight);
                frmPopup.CesBorderColor = CesBorderColor;
                frmPopup.lb.CesDisplayMember = CesDisplayMember;
                frmPopup.lb.CesValueMember = CesValueMember;
                frmPopup.lb.CesImageMember = CesImageMember;
                frmPopup.lb.CesShowStatusBar = CesShowStatusBar;
                frmPopup.lb.CesShowSearchBox = CesShowSearchBox;
                frmPopup.lb.CesShowImage = CesShowImage;
                frmPopup.lb.CesMultiSelect = false;
                frmPopup.lb.CesItemHeight = CesItemHeight;
                frmPopup.lb.CesShowIndicator = CesShowIndicator;
                frmPopup.lb.CesIndicatorColor = CesIndicatorColor;
                frmPopup.lb.BorderStyle = BorderStyle.None;
                frmPopup.lb.RightToLeft = RightToLeft;
                frmPopup.lb.CesDataSource(CesDataSource);
                frmPopup.ResumeLayout(true);
            }
        }

        private void SelectedItemChanged(object sender, CesListBox.Events.CesSelectionChangeEvent e)
        {
            CesSelectedItem = e.Item;
        }

        private void SelectedItemChanged(object sender, Ces.WinForm.UI.CesComboBox.Events.CesSelectionChangeEvent e)
        {
            CesSelectedItem = e.Item;
        }

        private void SetLoadingMode()
        {
            //جهت فعال کردن حالت بارگذاری، کنترل باید فعال باشد
            if (!this.Enabled)
                return;

            pnlButtonContainer.Enabled = !CesLoadingMode;
            txtSelectedItem.Visible = !CesLoadingMode;
            lblLoading.Visible = CesLoadingMode;
            Application.DoEvents();
        }

        private void SetTextBoxWidth()
        {
            int visibleButton = 0;

            if (CesShowClearButton)
                visibleButton += 1;

            if (CesShowAddItemButton)
                visibleButton += 1;

            if (CesShowEditItemButton)
                visibleButton += 1;

            if (CesShowLoadButton)
                visibleButton += 1;

            // btnOpen is always visible and its space must be set 20
            pnlButtonContainer.Width = 20 + (visibleButton * 20);

            if (RightToLeft == RightToLeft.No)
                txtSelectedItem.Left = 5;
            else if (RightToLeft == RightToLeft.Yes)
                txtSelectedItem.Left = pnlButtonContainer.Width + 5;

            txtSelectedItem.Width = pnlContainer.Width - 5 - pnlButtonContainer.Width - 5;
            txtSelectedItem.Top = (pnlContainer.Height / 2) - (txtSelectedItem.Height / 2);

            lblEnable.Left = 5;
            lblEnable.Width = pnlContainer.Width - 5 - pnlButtonContainer.Width - 5;
            lblEnable.Top = (pnlContainer.Height / 2) - (lblEnable.Height / 2);

            lblLoading.Left = 5;
            lblLoading.Width = pnlContainer.Width - 5 - pnlButtonContainer.Width - 5;
            lblLoading.Top = (pnlContainer.Height / 2) - (lblLoading.Height / 2);
        }

        #endregion Custom Methods

        #region Control Methods

        private void CesSimpleComboBox_Paint(object sender, PaintEventArgs e)
        {
            this.lblEnable.BackColor = CesBackColor;
            this.txtSelectedItem.BackColor = CesBackColor;
            this.lblLoading.BackColor = CesBackColor;
            this.GenerateBorder(this);
        }

        private void frmDeactivated(object? sender, EventArgs e)
        {
            // frmPopup.Hide();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            DropDown();
        }

        private void DropDown()
        {
            if (CesDataSource == null)
                return;

            ReadyPopup();

            if (CesMultiColumnMode)
            {
                frmPopupMultiColumn.CesTheme = this.cesTheme;
                frmPopupMultiColumn.ShowDialog(this);
            }
            else
            {
                frmPopup.CesTheme = this.cesTheme;
                frmPopup.ShowDialog(this);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            CesSelectedItem = null;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            CesAddItemClicked?.Invoke(this, new UI.CesComboBox.Events.CesAddItemEvent());
        }

        private void btnReloadData_Click(object sender, EventArgs e)
        {
            CesLoadClicked?.Invoke(this, new UI.CesComboBox.Events.CesReloadDataEvent());
        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            CesEditItemClicked?.Invoke(this, new UI.CesComboBox.Events.CesEditItemEvent());
        }

        private void CesComboBox_Enter(object sender, EventArgs e)
        {
            txtSelectedItem.Focus();

            if (CesDropDownOnFocus)
                DropDown();
        }

        #endregion Control Methods

        #region Override Methods

        public override RightToLeft RightToLeft
        {
            get { return base.RightToLeft; }
            set
            {
                base.RightToLeft = value;

                this.SuspendLayout();
                txtSelectedItem.RightToLeft = value;

                if (value == RightToLeft.Yes)
                {
                    pnlButtonContainer.Dock = DockStyle.Left;
                    btnEditItem.BringToFront();
                    btnClear.BringToFront();
                    btnReloadData.BringToFront();
                    btnAddItem.BringToFront();
                    btnOpen.BringToFront();
                }
                else if (value == RightToLeft.No)
                {
                    pnlButtonContainer.Dock = DockStyle.Right;
                    btnEditItem.BringToFront();
                    btnClear.BringToFront();
                    btnReloadData.BringToFront();
                    btnAddItem.BringToFront();
                    btnOpen.BringToFront();
                }

                SetOptionButtonVisibility();
                this.ResumeLayout(true);
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            this.txtSelectedItem.Focus();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            //برای آنکه تنظیمات به منظور نمایشکنترل هایصحیح دچار مشکل نشود
            //در زمان فعال و یا غیر فعال کردن کنترل باید حالت بارگذاری کنترل
            //فالس باشد
            cesLoadingMode = false;

            if (this.Enabled)
            {
                lblEnable.Text = string.Empty;
                lblEnable.Visible = !this.Enabled;

                txtSelectedItem.Visible = this.Enabled;

                CesBorderColor = currentBorderColor;
            }
            else
            {
                txtSelectedItem.Visible = this.Enabled;

                lblEnable.Left = txtSelectedItem.Left;
                lblEnable.Top = txtSelectedItem.Top;
                lblEnable.Width = txtSelectedItem.Width;
                lblEnable.Text = txtSelectedItem.Text;
                lblEnable.ForeColor = Color.DarkGray;
                lblEnable.Visible = !this.Enabled;

                currentBorderColor = CesBorderColor;
                CesBorderColor = Color.Silver;
            }
        }

        private void pnlContainer_Resize(object sender, EventArgs e)
        {
            SetTextBoxWidth();
        }

        #endregion Override Methods

        #region Public Methods

        /// <summary>
        /// بصورت پیشفرض مقدار CesValueMember را بر میگرداند اما می‌توان نام پروپرتی‌های دیگری را نیز
        /// با معرفی نام پروپرتی به عنوان پارامتر ورودی متد بدست آورد
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public SelectedValue<T?> GetValue<T>(string propertyName = "")
        {
            if (CesSelectedItem == null)
                return new SelectedValue<T?> { Value = default };

            string exceptionMessage = "Property name is not valid";

            if (string.IsNullOrWhiteSpace(propertyName)
                && string.IsNullOrWhiteSpace(CesValueMember))
                throw new Exception(exceptionMessage);

            if (CesMultiColumnMode)
            {
                return (T?)((DataGridViewRow)CesSelectedItem).Cells[CesValueMember].Value;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(propertyName)
                    && !string.IsNullOrWhiteSpace(CesValueMember))
                    propertyName = CesValueMember;

                var propertyInfo =
                    CesSelectedItem == null ?
                    null :
                    CesSelectedItem?.GetType().GetProperty(propertyName);

                if (propertyInfo is null)
                    throw new Exception(exceptionMessage);

                var value = propertyInfo.GetValue(CesSelectedItem);
                var result = (T?)value;
                return result;
            }
        }

        public void GoToValueMember<T>(T searchValue)
        {
            if (searchValue == null)
            {
                CesSelectedItem = null;
                return;
            }

            if (CesMultiColumnMode)
            {
                foreach (DataGridViewRow row in frmPopupMultiColumn.dgv.Rows)
                    if (row.Cells[CesValueMember].Value.ToString() == searchValue.ToString())
                    {
                        row.Selected = true;
                        CesSelectedItem = row;
                        return;
                    }

                //اگرجستجو به نتیجه نرسید باید مقدار انتخابی قبلی نول شود
                CesSelectedItem = null;
            }

            // Ensure CesDataSource is not null
            if (CesDataSource is not IEnumerable<object> source)
            {
                CesSelectedItem = null;
                return;
            }

            foreach (var item in source)
            {
                if (item == null)
                    continue;

                var propertyInfo = item.GetType().GetProperty(CesValueMember);

                if (propertyInfo == null)
                    continue;

                var propertyValue = propertyInfo.GetValue(item);

                if (Equals(propertyValue, searchValue))
                {
                    CesSelectedItem = item;
                    return;
                }
            }

            //اگر در جستجو چیزی پیدا نشود مقدار انتخاب شده برابر نول خواهد شد
            CesSelectedItem = null;
        }

        public void GoToDisplayMember<T>(T searchValue)
        {
            if (searchValue == null)
            {
                CesSelectedItem = null;
                return;
            }

            if (CesMultiColumnMode)
            {
                foreach (DataGridViewRow row in frmPopupMultiColumn.dgv.Rows)
                    if (row.Cells[CesDisplayMember].Value.ToString() == searchValue.ToString())
                    {
                        row.Selected = true;
                        CesSelectedItem = row;
                        return;
                    }

                //اگرجستجو به نتیجه نرسید باید مقدار انتخابی قبلی نول شود
                CesSelectedItem = null;
            }

            // Ensure CesDataSource is not null
            if (CesDataSource is not IEnumerable<object> source)
            {
                CesSelectedItem = null;
                return;
            }

            foreach (var item in source)
            {
                if (item == null)
                    continue;

                var propertyInfo = item.GetType().GetProperty(CesDisplayMember);
                if (propertyInfo == null)
                    continue;

                var propertyValue = propertyInfo.GetValue(item);

                if (Equals(propertyValue, searchValue))
                {
                    CesSelectedItem = item;
                    return;
                }
            }

            //اگر در جستجو چیزی پیدا نشود مقدار انتخاب شده برابر نول خواهد شد
            CesSelectedItem = null;
        }

        /// <summary>
        /// جستجوی آیتم با تعیین نام ویژگی
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="searchValue">Value to serach</param>
        /// <param name="propertyName">Property name if data is a class</param>
        public void GoTo<T>(T searchValue, string propertyName)
        {
            if (searchValue == null || string.IsNullOrEmpty(propertyName))
            {
                CesSelectedItem = null;
                return;
            }

            if (CesMultiColumnMode)
            {
                foreach (DataGridViewRow row in frmPopupMultiColumn.dgv.Rows)
                    if (row.Cells[propertyName].Value.ToString() == searchValue.ToString())
                    {
                        row.Selected = true;
                        CesSelectedItem = row;
                        return;
                    }

                //اگرجستجو به نتیجه نرسید باید مقدار انتخابی قبلی نول شود
                CesSelectedItem = null;
            }

            // Ensure CesDataSource is not null
            if (CesDataSource is not IEnumerable<object> source)
            {
                CesSelectedItem = null;
                return;
            }

            foreach (var item in source)
            {
                if (item == null)
                    continue;

                var propertyInfo = item.GetType().GetProperty(propertyName);

                if (propertyInfo == null)
                    continue;

                var propertyValue = propertyInfo.GetValue(item);

                if (Equals(propertyValue, searchValue))
                {
                    CesSelectedItem = item;
                    return;
                }
            }

            //اگر در جستجو چیزی پیدا نشود مقدار انتخاب شده برابر نول خواهد شد
            CesSelectedItem = null;
        }

        /// <summary>
        /// دریافت عبارت نمایش داده شده در کمبوباکس
        /// </summary>
        /// <returns></returns>
        public string? GetDisplayMember()
        {
            if (CesSelectedItem == null)
                return null;

            return txtSelectedItem.Text;
        }

        private void txtSelectedItem_KeyDown(object sender, KeyEventArgs e)
        {            
            if (CesLock || e.KeyCode != Keys.Enter)
                return;

            GoToDisplayMember(txtSelectedItem.Text);
        }

        #endregion Public Methods
    }
}
