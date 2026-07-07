var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Customer/AllOrder/GetAll"
        },
        "columns": [
            { "data": "id", "width": "10%" },
            {
                "data": "orderDate",
                "render": function (data) {
                    return data.split('T')[0];
                },
                "width": "20%"
            },
            { "data": "applicationUser.name", "width": "25%" },
            { "data": "orderTotal", "width": "15%", "className": "text-right" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Customer/AllOrder/Details/${data}"class="btn btn-success text-white">
                                <i class="fas fa-edit"></i> Order Details
                            </a>
                        </div>`;
                }, "width": "30%"
            }
        ],
        "pageLength": 10,
        "responsive": true,
        "footerCallback": function (row, data, start, end, display) {
            var api = this.api();

            // Total calculate karne ke liye helper function
            var intVal = function (i) {
                return typeof i === 'string' ? i.replace(/[\$,]/g, '') * 1 : typeof i === 'number' ? i : 0;
            };

            // Poore database ke saare pages ka Grand Total
            var total = api
                .column(3) // Column index 3 (Total Amount wala column)
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Footer update karein (Format: ₹ or $ jo bhi aap use kar rahe ho)
            $(api.column(3).footer()).html(
                '<strong>' + total.toFixed(2) + '</strong>'
            );
        }
    });
}