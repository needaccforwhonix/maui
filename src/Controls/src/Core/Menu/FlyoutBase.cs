#nullable disable
namespace Microsoft.Maui.Controls
{
	public abstract class FlyoutBase : Element, IFlyout
	{
		/// <summary>Bindable property for attached property <c>ContextFlyout</c>.</summary>
		public static readonly BindableProperty ContextFlyoutProperty = BindableProperty<FlyoutBase>.CreateCompatible("ContextFlyout", typeof(FlyoutBase), null,
			propertyChanged: (bo, oldV, newV) =>
			{
				bo.AddRemoveLogicalChildren(oldV, newV);
			});

		public static void SetContextFlyout(BindableObject b, FlyoutBase value)
		{
			b.SetValue((BindableProperty<FlyoutBase>)ContextFlyoutProperty, value);
		}

		public static FlyoutBase GetContextFlyout(BindableObject b)
		{
			return b.GetValue((BindableProperty<FlyoutBase>)ContextFlyoutProperty);
		}
	}
}
