module dut(input logic [7:0] data, output logic [3:0] count);
  function automatic [3:0] popcount(input logic [7:0] value);
    integer i;
    begin
      // TODO: initialize and accumulate value[i]
    end
  endfunction
  assign count = popcount(data);
endmodule
