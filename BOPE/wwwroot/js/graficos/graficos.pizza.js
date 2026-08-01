
function iniciarGrafico_pizza_qtd(containerID, titulo) {
    let cores = [ouroclaro, scarlet, ouroclaro_80, ouroclaro_30, ouroclaro_50]
    var chartDom = document.getElementById(containerID);

    if (!chartDom) return;

    var raw = chartDom.getAttribute("data-chart");

    if (!raw || raw === "undefined") {
        console.error("data-chart inválido:", raw);
        return;
    }

    var data = JSON.parse(raw);
    var myChart = echarts.init(chartDom);

    option = {
        title: {
            text: titulo,
            left: 'center',
            top: '0'
        },
        tooltip: {
            trigger: 'item',
            formatter: function (params) { return `${params.value.toFixed(1)}` }
        },
        //legend: {
        //    top: '20%',
        //    left: 'center'
        //},
        label: {
            show: true,
            formatter: function (params) {
                return `${params.name}\n ${params.percent.toFixed(1)}% \n ${params.value.toFixed(0)}`;
            }
        },
        series: [{
            type: 'pie',
            top: 50,
            radius: ['40%', '70%'],
            data: data.series.map((valor, index) => ({
                value: valor,
                name: data.xAxis[index],
                itemStyle: {
                    color: cores[index % cores.length]
                }
            }))
        }]
    };

    myChart.setOption(option);
}