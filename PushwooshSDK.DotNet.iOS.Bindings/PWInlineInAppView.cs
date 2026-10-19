using System;
using Foundation;
using ObjCRuntime;
using UIKit;

namespace Com.Pushwoosh.iOS
{
    // The native iOS SDK removed inline in-apps in 7.x with no replacement. The type stays so code
    // that referenced it still compiles, but it is a plain empty view now: it is not bound to a
    // native class, because the static registrar would reference that class and the app would fail
    // to link.
    [Obsolete("Inline in-apps were removed from the native Pushwoosh iOS SDK in 7.x. This view shows nothing.")]
    public class PWInlineInAppView : UIView
    {
        public PWInlineInAppView()
        {
        }

        [Export("initWithCoder:")]
        public PWInlineInAppView(NSCoder coder) : base(coder)
        {
        }

        protected PWInlineInAppView(NSObjectFlag t) : base(t)
        {
        }

        protected internal PWInlineInAppView(NativeHandle handle) : base(handle)
        {
        }

        public virtual string Identifier { get; set; } = string.Empty;
    }
}
