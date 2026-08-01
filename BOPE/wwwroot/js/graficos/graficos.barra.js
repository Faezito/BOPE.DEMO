function iniciarGrafico_barra(containerID, titulo, tipo = null) {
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

    var option = {
        title: {
            text: titulo,
            left: 'center',
            top: '0'
        },
        tooltip: {
            trigger: 'axis',
            axisPointer: { type: 'shadow' }
        },
        xAxis: {
            data: data.xAxis,
            type: 'category',
            axisLabel: {
                interval: 0,
                formatter: function (value) {
                    return value.split(' ').join('\n');
                }
            }
        },
        yAxis: {},
        series: [{
            type: 'bar',
            data: data.series.map((valor, index) => ({
                value: valor,
                itemStyle: {
                    color: cores[index % cores.length]
                }
            })),
            label: {
                show: true,
                formatter: function (params) {
                    return `${params.value}`;
                }
            },
        }]
    };

    myChart.setOption(option);
}
