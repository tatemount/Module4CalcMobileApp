namespace Module4TateMount;

public partial class CalcMobileApp : ContentPage
{
    private string _gender = "";

    public CalcMobileApp()
    {
        InitializeComponent();
    }

    private void OnMaleSelected(object sender, EventArgs e)
    {
        _gender = "Male";
        MaleImg.Opacity = 1.0; FemaleImg.Opacity = 0.5;
        CalculateBMI();
    }

    private void OnFemaleSelected(object sender, EventArgs e)
    {
        _gender = "Female";
        FemaleImg.Opacity = 1.0; MaleImg.Opacity = 0.5;
        CalculateBMI();
    }

    private void OnInputChanged(object sender, ValueChangedEventArgs e) => CalculateBMI();

    private void CalculateBMI()
    {
        if (string.IsNullOrEmpty(_gender) || HeightSlider.Value == 0) return;

        double bmi = (WeightSlider.Value / Math.Pow(HeightSlider.Value, 2)) * 703;
        BmiResultLabel.Text = $"BMI: {bmi:F1}";
        UpdateStatusAndRecs(bmi);
    }

    private void UpdateStatusAndRecs(double bmi)
    {
        string status = "";
        string rec = "";

        if (_gender == "Male")
        {
            if (bmi < 18.5) { status = "Underweight"; rec = "Increase caloric intake with nutrient-dense foods."; }
            else if (bmi < 25) { status = "Normal weight"; rec = "Maintain your current balanced diet and exercise."; }
            else if (bmi < 30) { status = "Overweight"; rec = "Incorporate more cardio and monitor portion sizes."; }
            else { status = "Obese"; rec = "Consult a healthcare provider for a structured plan."; }
        }
        else
        { // Female
            if (bmi < 18) { status = "Underweight"; rec = "Focus on healthy fats and strength training."; }
            else if (bmi < 24) { status = "Normal weight"; rec = "Keep up the healthy lifestyle habits."; }
            else if (bmi < 29) { status = "Overweight"; rec = "Prioritize whole foods and daily physical activity."; }
            else { status = "Obese"; rec = "Focus on sustainable lifestyle changes and professional guidance."; }
        }

        StatusLabel.Text = $"Status: {status}";
        RecLabel.Text = rec;
    }
}