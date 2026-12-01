#if __IOS__ || MACCATALYST
using PlatformView = Microsoft.Maui.Platform.MauiPicker;
#elif MONOANDROID
using PlatformView = Microsoft.Maui.Platform.MauiPicker;
#elif WINDOWS
using PlatformView = Microsoft.UI.Xaml.Controls.ComboBox;
#elif !PLATFORM || (!IOS && !ANDROID)
using PlatformView = System.Object;
#endif

namespace Microsoft.Maui.Handlers
{
	public partial class PickerHandler : IPickerHandler
	{
		public static IPropertyMapper<IPicker, IPickerHandler> Mapper = CreateMapper();

		static IPropertyMapper<IPicker, IPickerHandler> CreateMapper()
		{
			var mapper = new PropertyMapper<IPicker, PickerHandler>(ViewMapper)
			{
#if __ANDROID__ || WINDOWS
				[nameof(IPicker.Background)] = MapBackground,
#endif
#if __ANDROID__
				[nameof(IView.IsEnabled)] = MapIsEnabled,
#endif
				[nameof(IPicker.CharacterSpacing)] = MapCharacterSpacing,
				[nameof(IPicker.Font)] = MapFont,
				[nameof(IPicker.SelectedIndex)] = MapSelectedIndex,
				[nameof(IPicker.TextColor)] = MapTextColor,
				[nameof(IPicker.Title)] = MapTitle,
				[nameof(IPicker.TitleColor)] = MapTitleColor,
				[nameof(ITextAlignment.HorizontalTextAlignment)] = MapHorizontalTextAlignment,
				[nameof(ITextAlignment.VerticalTextAlignment)] = MapVerticalTextAlignment,
				[nameof(IPicker.Items)] = MapItems,
				[nameof(IPicker.IsOpen)] = MapIsOpen,
				[nameof(IPickerClearButton.IsClearButtonVisible)] = MapIsClearButtonVisible,
			};
#if __IOS__ || MACCATALYST
			mapper[nameof(IView.IsEnabled)] = (handler, picker) =>
			{
				mapper.UpdateChainedProperty(nameof(IView.IsEnabled), handler, picker);
				handler.UpdateValue(nameof(IPickerClearButton.IsClearButtonVisible));
			};
#endif
			return mapper.WithFrameworkMappingsSealed();
		}

		public static CommandMapper<IPicker, IPickerHandler> CommandMapper = new(ViewCommandMapper)
		{
#if ANDROID
			[nameof(IPicker.Focus)] = MapFocus,
			[nameof(IPicker.Unfocus)] = MapUnfocus
#elif MACCATALYST
			[nameof(IPicker.Unfocus)] = MapUnfocus
#endif
		};

		public PickerHandler() : base(Mapper, CommandMapper)
		{
		}

		public PickerHandler(IPropertyMapper? mapper)
			: base(mapper ?? Mapper, CommandMapper)
		{
		}

		public PickerHandler(IPropertyMapper? mapper, CommandMapper? commandMapper)
			: base(mapper ?? Mapper, commandMapper ?? CommandMapper)
		{
		}

		IPicker IPickerHandler.VirtualView => VirtualView;

		PlatformView IPickerHandler.PlatformView => PlatformView;

		/// <summary>Updates the optional clear-selection affordance.</summary>
		/// <param name="handler">The picker handler.</param>
		/// <param name="picker">The picker.</param>
		public static void MapIsClearButtonVisible(IPickerHandler handler, IPicker picker)
		{
			if (handler is PickerHandler pickerHandler)
				pickerHandler.UpdateClearButton();
		}

		partial void UpdateClearButton();
	}
}
