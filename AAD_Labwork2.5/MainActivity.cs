using AAD_Labwork2._5;
using Android.App;
using Android.OS;
using Android.Widget;
using AndroidX.Fragment.App;
using FragmentManager = AndroidX.Fragment.App.FragmentManager;
using FragmentTransaction = AndroidX.Fragment.App.FragmentTransaction;

namespace AAD_Labwork2._5
{
	[Activity(Label = "Фрагменты", MainLauncher = true)]
	public class MainActivity : FragmentActivity
	{
		private FrameLayout _fragmentContainer;
		private Button _firstFragmentButton;
		private Button _secondFragmentButton;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_main);

			// Инициализируем UI элементы
			_fragmentContainer = FindViewById<FrameLayout>(Resource.Id.fragmentContainer);
			_firstFragmentButton = FindViewById<Button>(Resource.Id.firstFragmentButton);
			_secondFragmentButton = FindViewById<Button>(Resource.Id.secondFragmentButton);

			// Устанавливаем обработчики нажатий на кнопки
			_firstFragmentButton.Click += FirstFragmentButton_Click;
			_secondFragmentButton.Click += SecondFragmentButton_Click;

			// При запуске приложения показываем первый фрагмент
			if (savedInstanceState == null)
			{
				LoadFragment(new FirstFragment());
			}
		}

		private void FirstFragmentButton_Click(object sender, System.EventArgs e)
		{
			LoadFragment(new FirstFragment());
		}

		private void SecondFragmentButton_Click(object sender, System.EventArgs e)
		{
			LoadFragment(new SecondFragment());
		}

		private void LoadFragment(AndroidX.Fragment.App.Fragment fragment)
		{
			// Получаем FragmentManager
			FragmentManager fragmentManager = SupportFragmentManager;

			// Начинаем транзакцию
			FragmentTransaction transaction = fragmentManager.BeginTransaction();

			// Заменяем содержимое контейнера новым фрагментом
			transaction.Replace(Resource.Id.fragmentContainer, fragment);

			// Добавляем транзакцию в стек возврата
			transaction.AddToBackStack(null);

			// Фиксируем транзакцию
			transaction.Commit();
		}

		// Обработка нажатия системной кнопки "Назад"
		public override void OnBackPressed()
		{
			// Если в стеке возврата есть фрагменты, возвращаемся к предыдущему
			if (SupportFragmentManager.BackStackEntryCount > 0)
			{
				SupportFragmentManager.PopBackStack();
			}
			else
			{
				base.OnBackPressed();
			}
		}
	}
}