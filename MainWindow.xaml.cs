using Alimea.Services;

private async void RemplirBase_Click(object sender, RoutedEventArgs e)
{
    var service = new RandomUserService();
    var salaries = await service.GetRandomSalariesAsync(10);
    service.InsererSalariesEnBase(salaries);
    MessageBox.Show("10 salariés ajoutés à la base !");
}
