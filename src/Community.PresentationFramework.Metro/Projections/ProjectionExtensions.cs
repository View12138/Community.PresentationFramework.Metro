#pragma warning disable IDE0130

using Metro.Projections;

namespace System.Windows;

public static class ProjectionExtensions
{
    extension(DependencyObject element)
    {
        public Projection Projection
        {
            get => (Projection)element.GetValue(ProjectionService.ProjectionProperty);
            set => element.SetValue(ProjectionService.ProjectionProperty, value);
        }

        public bool PreferShader
        {
            get => (bool)element.GetValue(ProjectionService.PreferShaderProperty);
            set => element.SetValue(ProjectionService.PreferShaderProperty, value);
        }
        public double PerspectiveDepth
        {
            get => (double)element.GetValue(ProjectionService.PerspectiveDepthProperty);
            set => element.SetValue(ProjectionService.PerspectiveDepthProperty, value);
        }
        public HitTestPolicy HitTestPolicy
        {
            get => (HitTestPolicy)element.GetValue(ProjectionService.HitTestPolicyProperty);
            set => element.SetValue(ProjectionService.HitTestPolicyProperty, value);
        }
        public EffectConflictBehavior EffectConflictBehavior
        {
            get => (EffectConflictBehavior)element.GetValue(ProjectionService.EffectConflictBehaviorProperty);
            set => element.SetValue(ProjectionService.EffectConflictBehaviorProperty, value);
        }
    }

}

#pragma warning restore IDE0130