function iniciarGrafico_piramide_populacional(containerID, titulo) {
    let coresHomens = ouroclaro
    let coresMulheres = scarlet

    var chartDom = document.getElementById(containerID);
    if (!chartDom) return;

    var raw = chartDom.getAttribute("data-chart");
    if (!raw || raw === "undefined") {
        console.error("data-chart inválido:", raw);
        return;
    }

    var data = JSON.parse(raw);
    // Estrutura esperada no data-chart:
    // {
    //   faixas: ['0 a 4', '5 a 9', ...],
    //   homens: [7200, 7800, ...],
    //   mulheres: [6900, 7500, ...]
    // }

    var myChart = echarts.init(chartDom);

    var maxVal = Math.max(...data.homens, ...data.mulheres);
    var eixoMax = Math.ceil(maxVal / 3) * 3;

    option = {
        title: {
            text: titulo,
            left: 'center',
            top: '0'
        },
        tooltip: {
            trigger: 'axis',
            axisPointer: { type: 'shadow' },
            formatter: function (params) {
                var faixa = params[0].name;
                var h = Math.abs(params[0].value).toLocaleString();
                var m = Math.abs(params[1].value).toLocaleString();
                return `${faixa}<br/>Homens: ${h}<br/>Mulheres: ${m}`;
            }
        },
        legend: {
            top: '18%',
            left: 'center',
            data: ['Homens', 'Mulheres']
        },
        grid: {
            top: '30%',
            bottom: '5%',
            left: '80px',
            right: '20px',
            containLabel: true
        },
        xAxis: {
            type: 'value',
            min: -eixoMax,
            max: eixoMax,
            axisLabel: {
                formatter: function (v) {
                    return Math.abs(v).toLocaleString();
                }
            },
            splitLine: {
                lineStyle: { type: 'dashed', opacity: 0.4 }
            }
        },
        yAxis: {
            type: 'category',
            data: data.faixas,
            axisLine: { show: false },
            axisTick: { show: false },
            axisLabel: { fontSize: 11, overflow: 'break' }
        },
        series: [
            {
                name: 'Homens',
                type: 'bar',
                stack: 'pop',
                data: data.homens.map(v => -v),
                itemStyle: { color: coresHomens },
                label: {
                    show: false
                }
            },
            {
                name: 'Mulheres',
                type: 'bar',
                stack: 'pop',
                data: data.mulheres,
                itemStyle: { color: coresMulheres },
                label: {
                    show: false
                }
            }
        ]
    };

    myChart.setOption(option);
}