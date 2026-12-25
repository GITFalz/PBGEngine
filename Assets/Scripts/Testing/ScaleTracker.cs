using PBG.MathLibrary;
using PBG.NewUI;

public partial class TestUI
{
    public struct ScaleTracker
    {
        Axis _axis = Axis.Width;
        float _track = 0;
        UICol? _parent;
        UIElement? _scale;

        public ScaleTracker() {}

        public void Track(float value, UICol? parent, UIElement scale)
        {
            _track = value;
            _parent = parent;
            _scale = scale;
        }

        public void TrackWidth(UICol? parent, UIElement scale)
        {
            _axis = Axis.Width;
            Track(scale.Width, parent, scale);
        }

        public void TrackHeight(UICol? parent, UIElement scale)
        {
            _axis = Axis.Height;
            Track(scale.Height, parent, scale);
        }

        public void Move(float delta, float min, float max)
        {
            if (delta == 0)
                return;

            _track += delta;

            var clamp = Mathf.Clamp(_track, min, max);
            _ = _axis == Axis.Width ? _scale?.Wpx(clamp) : _scale?.Hpx(clamp);
            _parent?.UpdateScale();
            _parent?.UpdatePosition();
        }
    }
}