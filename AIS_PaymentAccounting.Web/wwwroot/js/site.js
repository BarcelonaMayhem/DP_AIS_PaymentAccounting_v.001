$(document).ready(function () {
    $('.delete-confirm').click(function (e) {
        if (!confirm('Вы уверены?')) e.preventDefault();
    });
    $('#contractSelect').change(function () {
        var contractId = $(this).val();
        if (contractId) {
            $.getJSON('/Payments/CalculateDebt', { contractId: contractId }, function (data) {
                $('#debtAmount').text(data.debt.toFixed(2));
                $('#penaltyAmount').text(data.penalty.toFixed(2));
                $('#totalAmount').text(data.total.toFixed(2));
            });
        }
    });
    setTimeout(function () { $('.alert').fadeOut('slow'); }, 5000);
});