using System;
using System.Diagnostics.Contracts;
using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.UserInterface.RichText;
using Robust.Shared.Collections;
using Robust.Shared.IoC;
using Robust.Shared.Localization;
using Robust.Shared.Maths;
using Robust.Shared.Timing;
using Robust.Shared.Utility;
using TerraFX.Interop.Windows;

namespace Robust.Client.UserInterface.Controls
{
    /// <summary>
    ///     A control replacement of the old Output panel, complete with a control heirarchy instead of a dynamically regenerated UI every frame.
    /// </summary>
    [Virtual]
    public partial class ChatPanel : Control
    {
        public const string StyleClassOutputPanelScrollDownButton = "outputPanelScrollDownButton";

        [Dependency] private MarkupTagManager _tagManager = default!;

        private readonly BoxContainer _messageBox;

        public const string StylePropertyStyleBox = "stylebox";

        private const int MaxMessages = 150;

        public bool ShowScrollDownButton
        {
            get => _showScrollDownButton;
            set
            {
                _showScrollDownButton = value;
                _updateScrollButtonVisibility();
            }
        }

        private bool _showScrollDownButton;

        private bool _isAtBottom = true;

        private float _totalContentHeight;
        private bool _firstLine = true;
        private StyleBox? _styleBoxOverride;
        private ScrollContainer _scrollContainer;
        private Button _scrollDownButton;

        public bool ScrollFollowing { get; set; } = true;

        private bool _invalidOnVisible;

        public float MessageSpacing { get; set; }

        public ChatPanel()
        {
            IoCManager.InjectDependencies(this);
            MouseFilter = MouseFilterMode.Pass;
            RectClipContent = true;

            _scrollContainer = new ScrollContainer()
            {
                Name = "scrollBox",
                HorizontalExpand = true,
                VerticalExpand = true,
                HScrollEnabled = false,
            };
            AddChild(_scrollContainer);
            _messageBox = new BoxContainer
            {
                Orientation = BoxContainer.LayoutOrientation.Vertical,
                HorizontalExpand = true,
                VerticalExpand = true,
            };
            _scrollContainer.AddChild(_messageBox);
            AddChild(_scrollDownButton = new Button()
            {
                Name = "scrollLiveBtn",
                StyleClasses = { StyleClassOutputPanelScrollDownButton },
                VerticalAlignment = VAlignment.Bottom,
                HorizontalAlignment = HAlignment.Center,
                Text = String.Format("⬇    {0}    ⬇", Loc.GetString("output-panel-scroll-down-button-text")),
                MaxWidth = 300,
                Visible = false,
            });

            _scrollDownButton.OnPressed += _ => ScrollToBottom();
        }

        protected override void FrameUpdate(FrameEventArgs args)
        {
            base.FrameUpdate(args);
            var testmessage = new FormattedMessage();
            testmessage.AddMarkupOrThrow("you're GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED GROUNDED ");
            for (var i = 0; i < 1; i++)
            {
                AddMessage(testmessage);
            }
        }


        public int EntryCount => _messageBox.ChildCount;

        public StyleBox? StyleBoxOverride
        {
            get => _styleBoxOverride;
            set
            {
                _styleBoxOverride = value;
                InvalidateMeasure();
            }
        }

        public void AddText(string text)
        {
            var msg = new FormattedMessage();
            msg.AddText(text);
            AddMessage(msg);
        }

        public void AddMessage(FormattedMessage message, Color? defaultColor = null)
        {
            var messageEntry = CreateMessageRichTextLabel(message, defaultColor);
            if (_scrollContainer.GetScrollValue().Y > 0f)
            {
                ScrollToBottom();
            }
            AddToParent(messageEntry);
        }

        private void AddToParent(Control control)
        {
            if(EntryCount > 0 && EntryCount >= MaxMessages )
                _messageBox.GetChild(0)?.Dispose();
            _messageBox.AddChild(control);
        }

        public void AddControlAsMessage(Control controlToAdd)
        {
            AddToParent(controlToAdd);
            if (_scrollContainer.GetScrollValue().Y <= 1f)
            {
                ScrollToBottom();
            }
        }

        // Seems pointless, keeping it in just because it used to exist unused.

        public void SetMessage(Index index, FormattedMessage message, Color? defaultColor = null)
        {
            var messageEntry = CreateMessageRichTextLabel(message, defaultColor);
            _messageBox.AddChild(messageEntry);
            messageEntry.SetPositionInParent(index.Value);
        }

        private static RichTextLabel CreateMessageRichTextLabel(FormattedMessage message, Color? defaultColor)
        {
            var messageLabel = new RichTextLabel();

            messageLabel.SetMessage(message, defaultColor);
            return messageLabel;
        }

        public void ScrollToBottom()
        {
            _scrollContainer.ScrollToBottom();
        }

        protected override Vector2 MeasureOverride(Vector2 availableSize)
        {
            return _getStyleBox()?.MinimumSize ?? Vector2.Zero;
        }

        public void Clear()
        {
            _messageBox.RemoveAllChildren();
        }

        [Pure]
        private Font _getFont()
        {
            if (TryGetStyleProperty<Font>("font", out var font))
            {
                return font;
            }

            return UserInterfaceManager.ThemeDefaults.DefaultFont;
        }

        [Pure]
        private StyleBox? _getStyleBox()
        {
            if (StyleBoxOverride != null)
            {
                return StyleBoxOverride;
            }

            TryGetStyleProperty<StyleBox>(StylePropertyStyleBox, out var box);
            return box;
        }

        private void _updateScrollButtonVisibility()
        {
            _scrollDownButton.Visible = ShowScrollDownButton && !_isAtBottom;
        }
    }
}
